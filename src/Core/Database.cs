using System.IO;
using Microsoft.Data.Sqlite;

namespace Tonearm.Core;

public record StoredLyrics(string? Synced, string? Plain, string Source, int OffsetMs);

public sealed class Database : IDisposable
{
    readonly SqliteConnection db;
    readonly Lock gate = new();

    public Database()
    {
        Directory.CreateDirectory(Settings.Dir);
        db = new SqliteConnection($"Data Source={Path.Combine(Settings.Dir, "library.db")}");
        db.Open();
        Run("""
            PRAGMA journal_mode=WAL; PRAGMA synchronous=NORMAL; PRAGMA foreign_keys=ON;
            CREATE TABLE IF NOT EXISTS tracks(id INTEGER PRIMARY KEY, path TEXT NOT NULL UNIQUE COLLATE NOCASE,
              title TEXT, artist TEXT, album TEXT, album_artist TEXT, genre TEXT, year INT, track_no INT, disc_no INT,
              duration REAL, codec TEXT, bitrate INT, rate INT, bits INT, cover TEXT, added INT, mtime INT, size INT,
              liked INT DEFAULT 0, missing INT DEFAULT 0, lyrics INT DEFAULT 0);
            CREATE TABLE IF NOT EXISTS lyrics(track_id INTEGER PRIMARY KEY REFERENCES tracks(id) ON DELETE CASCADE, synced TEXT, plain TEXT, source TEXT, offset_ms INT DEFAULT 0);
            CREATE TABLE IF NOT EXISTS waveforms(track_id INTEGER PRIMARY KEY REFERENCES tracks(id) ON DELETE CASCADE, data BLOB);
            CREATE TABLE IF NOT EXISTS playlists(id INTEGER PRIMARY KEY, name TEXT NOT NULL);
            CREATE TABLE IF NOT EXISTS playlist_items(id INTEGER PRIMARY KEY, playlist_id INT REFERENCES playlists(id) ON DELETE CASCADE, track_id INT REFERENCES tracks(id) ON DELETE CASCADE);
            CREATE INDEX IF NOT EXISTS ix_items ON playlist_items(playlist_id);
            """);
        if (Query("SELECT 1 FROM pragma_table_info('tracks') WHERE name='timing_checked'", _ => 1).Count == 0)
            Run("ALTER TABLE tracks ADD COLUMN timing_checked INT DEFAULT 0");
        // Some files carry an invisible byte-order mark inside their tags.
        Run("""
            UPDATE tracks SET title=replace(title,char(65279),''), artist=replace(artist,char(65279),''), album=replace(album,char(65279),''), album_artist=replace(album_artist,char(65279),''), genre=replace(genre,char(65279),'')
            WHERE instr(title||artist||album||album_artist||genre, char(65279))
            """);
    }

    public void Dispose() { lock (gate) db.Dispose(); }

    SqliteCommand Cmd(string sql, params object?[] args)
    {
        var c = db.CreateCommand(); c.CommandText = sql;
        for (int i = 0; i < args.Length; i++) c.Parameters.AddWithValue("$" + i, args[i] ?? DBNull.Value);
        return c;
    }
    public void Run(string sql, params object?[] args) { lock (gate) { using var c = Cmd(sql, args); c.ExecuteNonQuery(); } }
    long Insert(string sql, params object?[] args) { lock (gate) { using var c = Cmd(sql + " RETURNING id", args); return (long)c.ExecuteScalar()!; } }
    List<T> Query<T>(string sql, Func<SqliteDataReader, T> f, params object?[] args)
    {
        lock (gate) { using var c = Cmd(sql, args); using var r = c.ExecuteReader(); var l = new List<T>(); while (r.Read()) l.Add(f(r)); return l; }
    }

    public List<Track> LoadTracks() => Query("SELECT id,path,title,artist,album,album_artist,genre,year,track_no,disc_no,duration,codec,bitrate,rate,bits,cover,added,mtime,size,liked,missing,lyrics,timing_checked FROM tracks", r => new Track
    {
        Id = r.GetInt64(0), Path = r.GetString(1), Title = r.GetString(2), Artist = r.GetString(3), Album = r.GetString(4), AlbumArtist = r.GetString(5), Genre = r.GetString(6),
        Year = r.GetInt32(7), TrackNo = r.GetInt32(8), DiscNo = r.GetInt32(9), Duration = r.GetDouble(10), Codec = r.GetString(11), Bitrate = r.GetInt32(12), SampleRate = r.GetInt32(13), Bits = r.GetInt32(14),
        CoverKey = r.IsDBNull(15) ? null : r.GetString(15), AddedAt = r.GetInt64(16), Mtime = r.GetInt64(17), Size = r.GetInt64(18), Liked = r.GetInt32(19) != 0, Missing = r.GetInt32(20) == 1, Hidden = r.GetInt32(20) == 2, Lyrics = (LyricsState)r.GetInt32(21), TimingChecked = r.GetInt32(22) != 0,
    });

    /// <summary>Adds or refreshes a track; its id, liked state, lyrics and playlists survive a refresh.</summary>
    public void SaveTrack(Track t) => t.Id = Insert("""
        INSERT INTO tracks(path,title,artist,album,album_artist,genre,year,track_no,disc_no,duration,codec,bitrate,rate,bits,cover,added,mtime,size,missing)
        VALUES($0,$1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12,$13,$14,$15,$16,$17,0)
        ON CONFLICT(path) DO UPDATE SET title=$1,artist=$2,album=$3,album_artist=$4,genre=$5,year=$6,track_no=$7,disc_no=$8,duration=$9,codec=$10,bitrate=$11,rate=$12,bits=$13,cover=$14,mtime=$16,size=$17,missing=0
        """, t.Path, t.Title, t.Artist, t.Album, t.AlbumArtist, t.Genre, t.Year, t.TrackNo, t.DiscNo, t.Duration, t.Codec, t.Bitrate, t.SampleRate, t.Bits, t.CoverKey, t.AddedAt, t.Mtime, t.Size);

    public void SetMissing(long id, bool m) => Run("UPDATE tracks SET missing=$1 WHERE id=$0", id, m ? 1 : 0);
    public void SetLiked(long id, bool on) => Run("UPDATE tracks SET liked=$1 WHERE id=$0", id, on ? 1 : 0);
    public void SetDuration(long id, double d) => Run("UPDATE tracks SET duration=$1 WHERE id=$0", id, d);
    public void Hide(long id) => Run("UPDATE tracks SET missing=2 WHERE id=$0", id);

    public StoredLyrics? GetLyrics(long id) => Query("SELECT synced,plain,source,offset_ms FROM lyrics WHERE track_id=$0",
        r => new StoredLyrics(r.IsDBNull(0) ? null : r.GetString(0), r.IsDBNull(1) ? null : r.GetString(1), r.IsDBNull(2) ? "" : r.GetString(2), r.GetInt32(3)), id).FirstOrDefault();
    public void SetTimingChecked(long id) => Run("UPDATE tracks SET timing_checked=1 WHERE id=$0", id);
    public void SaveLyrics(long id, StoredLyrics? l, LyricsState state)
    {
        lock (gate)
        {
            using var tx = db.BeginTransaction();
            using (var c = Cmd("DELETE FROM lyrics WHERE track_id=$0", id)) { c.Transaction = tx; c.ExecuteNonQuery(); }
            if (l != null) using (var c = Cmd("INSERT INTO lyrics(track_id,synced,plain,source,offset_ms) VALUES($0,$1,$2,$3,$4)", id, l.Synced, l.Plain, l.Source, l.OffsetMs)) { c.Transaction = tx; c.ExecuteNonQuery(); }
            using (var c = Cmd("UPDATE tracks SET lyrics=$1 WHERE id=$0", id, (int)state)) { c.Transaction = tx; c.ExecuteNonQuery(); }
            tx.Commit();
        }
    }
    public void SetLyricsOffset(long id, int ms) => Run("UPDATE lyrics SET offset_ms=$1 WHERE track_id=$0", id, ms);

    public byte[]? GetWaveform(long id) => Query("SELECT data FROM waveforms WHERE track_id=$0", r => (byte[])r[0], id).FirstOrDefault();
    public void SaveWaveform(long id, byte[] d) => Run("INSERT OR REPLACE INTO waveforms VALUES($0,$1)", id, d);
    public void DropWaveform(long id) => Run("DELETE FROM waveforms WHERE track_id=$0", id);

    public List<Playlist> LoadPlaylists() => Query("SELECT id,name FROM playlists ORDER BY id", r => new Playlist { Id = r.GetInt64(0), Name = r.GetString(1) });
    public long AddPlaylist(string name) => Insert("INSERT INTO playlists(name) VALUES($0)", name);
    public void RenamePlaylist(long id, string name) => Run("UPDATE playlists SET name=$1 WHERE id=$0", id, name);
    public void DeletePlaylist(long id) => Run("DELETE FROM playlists WHERE id=$0", id);
    public List<long> PlaylistTracks(long id) => Query("SELECT track_id FROM playlist_items WHERE playlist_id=$0 ORDER BY id", r => r.GetInt64(0), id);
    public void AddToPlaylist(long id, IEnumerable<long> tracks)
    {
        lock (gate)
        {
            using var tx = db.BeginTransaction();
            foreach (var t in tracks) { using var c = Cmd("INSERT INTO playlist_items(playlist_id,track_id) SELECT $0,$1 WHERE NOT EXISTS(SELECT 1 FROM playlist_items WHERE playlist_id=$0 AND track_id=$1)", id, t); c.Transaction = tx; c.ExecuteNonQuery(); }
            tx.Commit();
        }
    }
    public void RemoveFromPlaylist(long id, IEnumerable<long> tracks) { foreach (var t in tracks) Run("DELETE FROM playlist_items WHERE playlist_id=$0 AND track_id=$1", id, t); }
}
