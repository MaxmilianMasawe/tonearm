using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using Tonearm.Core;

namespace Tonearm.Views;

public partial class QueuePanel : UserControl
{
    static Player P => App.Player;
    Point start; QueueItem? dragged;

    public QueuePanel()
    {
        InitializeComponent();
        if (App.Player == null) return;
        List.ItemsSource = P.Queue;
        void Vis() => Empty.Visibility = P.Queue.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        P.Queue.CollectionChanged += (_, _) => Vis(); Vis();
        IsVisibleChanged += (_, _) => { if (IsVisible && P.Index >= 0) Dispatcher.BeginInvoke(() => { if (P.Index >= 0 && P.Index < P.Queue.Count) { List.ScrollIntoView(P.Queue[^1]); List.ScrollIntoView(P.Queue[P.Index]); } }); };
    }

    static T? Up<T>(object? o) where T : DependencyObject { var d = o as DependencyObject; while (d != null && d is not T) d = d is Visual ? VisualTreeHelper.GetParent(d) : LogicalTreeHelper.GetParent(d); return d as T; }
    static QueueItem? ItemAt(object src) => Up<ListBoxItem>(src)?.DataContext as QueueItem;

    void List_DoubleClick(object s, MouseButtonEventArgs e) { if (Up<ButtonBase>(e.OriginalSource) == null && ItemAt(e.OriginalSource) is { } q) P.PlayAt(P.Queue.IndexOf(q)); }
    void Remove_Click(object s, RoutedEventArgs e) => P.RemoveAt(P.Queue.IndexOf((QueueItem)((FrameworkElement)s).DataContext));
    void Clear_Click(object s, RoutedEventArgs e) => P.ClearUpcoming();
    void List_Key(object s, KeyEventArgs e)
    {
        if (List.SelectedItem is not QueueItem q) return;
        int i = P.Queue.IndexOf(q);
        if (e.Key == Key.Enter) P.PlayAt(i); else if (e.Key == Key.Delete) P.RemoveAt(i); else return;
        e.Handled = true;
    }
    void List_Menu(object s, ContextMenuEventArgs e)
    {
        e.Handled = true;
        if (ItemAt(e.OriginalSource) is not { } q) return;
        var m = new ContextMenu { PlacementTarget = List };
        MainWindow.Item(m, "Play now", () => P.PlayAt(P.Queue.IndexOf(q)));
        MainWindow.Item(m, "Move to next", () => { int i = P.Queue.IndexOf(q); if (i != P.Index) P.Move(i, i > P.Index ? P.Index + 1 : P.Index); });
        MainWindow.Item(m, "Remove from queue", () => P.RemoveAt(P.Queue.IndexOf(q)));
        m.IsOpen = true;
    }

    // drag to reorder
    void List_Down(object s, MouseButtonEventArgs e) { start = e.GetPosition(List); dragged = Up<ButtonBase>(e.OriginalSource) == null && Up<ScrollBar>(e.OriginalSource) == null ? ItemAt(e.OriginalSource) : null; }
    void List_Move(object s, MouseEventArgs e)
    {
        if (dragged == null || e.LeftButton != MouseButtonState.Pressed || Math.Abs(e.GetPosition(List).Y - start.Y) < 6) return;
        var d = dragged; dragged = null; DragDrop.DoDragDrop(List, new DataObject(typeof(QueueItem), d), DragDropEffects.Move);
    }
    void List_Over(object s, DragEventArgs e) { if (e.Data.GetDataPresent(typeof(QueueItem))) { e.Effects = DragDropEffects.Move; e.Handled = true; } }
    void List_Drop(object s, DragEventArgs e)
    {
        if (e.Data.GetData(typeof(QueueItem)) is not QueueItem d) return;
        e.Handled = true; int from = P.Queue.IndexOf(d), to = ItemAt(e.OriginalSource) is { } t ? P.Queue.IndexOf(t) : P.Queue.Count - 1;
        P.Move(from, to);
    }
}
