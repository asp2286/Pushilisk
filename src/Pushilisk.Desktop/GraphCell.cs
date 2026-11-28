using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Pushilisk.Graph;

namespace Pushilisk.Desktop;

public sealed class GraphCell : Control
{
    public static readonly StyledProperty<GraphRow?> RowProperty = AvaloniaProperty.Register<GraphCell, GraphRow?>(nameof(Row));
    private static readonly IBrush[] Colors = [Brush.Parse("#4FD5AC"), Brush.Parse("#D8B971"), Brush.Parse("#9293F5")];
    static GraphCell() => AffectsRender<GraphCell>(RowProperty);
    public GraphRow? Row { get => GetValue(RowProperty); set => SetValue(RowProperty, value); }
    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if (Row is not { } row) return;
        double X(int lane) => 20 + lane * 22;
        foreach (var edge in row.Edges)
        {
            var pen = new Pen(Colors[edge.FromLane % Colors.Length], 2);
            context.DrawLine(pen, new(X(edge.FromLane), edge.FromNode ? 24 : 0), new(X(edge.ToLane), 48));
        }
        if (row.HasIncoming) context.DrawLine(new Pen(Colors[row.Lane % Colors.Length], 2), new(X(row.Lane), 0), new(X(row.Lane), 24));
        context.DrawEllipse(Brush.Parse("#141B26"), new Pen(Colors[row.Lane % Colors.Length], 2.5), new(X(row.Lane), 24), 5, 5);
    }
}
