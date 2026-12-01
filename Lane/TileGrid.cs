    using Godot;
using System.Collections.Generic;

public partial class TileGrid : Node2D
{
    [Export] private int _width = 25;
    [Export] private Vector2 _laneSize = new(40, 96);
    [Export] private Vector2 _CellSize = new(32, 31);

    private static readonly Color HighlightColor = new(1f, 1f, 1f, 0.5f); // White
    private static readonly Color BlockedColor = new(1f, 0f, 0f, 0.5f); // Red

    private readonly HashSet<Vector2I> _occupied = new();
    private Vector2I? _hoveredCell;

    public bool IsInside(Vector2I cell) =>
        cell.X >= 0 && cell.X < _width && cell.Y == 0;

    public bool TryOccupy(Vector2I cell)
    {
        if (!IsInside(cell) || !_occupied.Add(cell))
            return false;

        QueueRedraw();
        return true;
    }

    public void Release(Vector2I cell)
    {
        if (_occupied.Remove(cell))
            QueueRedraw();
    }

    public Vector2I WorldToCell(Vector2 globalPosition)
    {
        Vector2 local = ToLocal(globalPosition) / _laneSize;
        return new Vector2I(Mathf.FloorToInt(local.X), Mathf.FloorToInt(local.Y));
    }

    public Vector2 CellToWorld(Vector2I cell) =>
        ToGlobal((new Vector2(cell.X, cell.Y) + new Vector2(0.5f, 0.5f)) * _laneSize);

    public void HoverAt(Vector2 globalPosition)
    {
        Vector2I cell = WorldToCell(globalPosition);
        Vector2I? hovered = IsInside(cell) ? cell : null;

        if (hovered == _hoveredCell)
            return;

        _hoveredCell = hovered;
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_hoveredCell is not Vector2I cell)
            return;

        Color color = _occupied.Contains(cell) ? BlockedColor : HighlightColor;
        Vector2 cellTopLeft = new Vector2(cell.X, cell.Y) * _laneSize;
        Vector2 offset = (_laneSize - _CellSize) / 2f;

        DrawRect(new Rect2(cellTopLeft + offset, _CellSize), color);
    }
}