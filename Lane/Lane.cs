using Godot;

public partial class Lane : Node2D
{
    [Signal] public delegate void BarrackDestroyedEventHandler(Lane lane);
    [Export] public int LaneIndex { get; set; }

    public Vector2 SpawnPosition => _spawnPoint.GlobalPosition;
    public Vector2 EndPosition => _endPoint.GlobalPosition;

    private Marker2D _spawnPoint;
    private Marker2D _endPoint;
    private Barack _barack;
    private TileGrid _tileGrid;

    public override void _Ready()
    {
        _spawnPoint = GetNode<Marker2D>("SpawnPoint");
        _endPoint = GetNode<Marker2D>("EndPoint");
        _barack = GetNode<Barack>("Barack");
        _tileGrid = GetNode<TileGrid>("Ground/TileGrid");

        _barack.Destroyed += OnBarrackDestroyed;
    }

    public Enemy SpawnEnemy(PackedScene enemyScene, EnemyStats stats)
    {
            var enemy = enemyScene.Instantiate<Enemy>();
        enemy.Stats = stats;
        AddChild(enemy);

        enemy.ReachedEnd += OnEnemyReachedEnd;
        enemy.GlobalPosition = SpawnPosition;
        enemy.StartMoving(EndPosition);
        return enemy;
    }

    public void HoverAt(Vector2 globalPosition) => _tileGrid.HoverAt(globalPosition);

    public bool ContainsPoint(Vector2 globalPosition) =>
        _tileGrid.IsInside(_tileGrid.WorldToCell(globalPosition));

    public RangedTower PlaceRangedTower(PackedScene rangedTowerScene, Vector2 globalPosition)
    {
        Vector2I cell = _tileGrid.WorldToCell(globalPosition);
        if (!_tileGrid.TryOccupy(cell))
            return null;

        var rangedTower = rangedTowerScene.Instantiate<RangedTower>();
        AddChild(rangedTower);
        rangedTower.GlobalPosition = _tileGrid.CellToWorld(cell);

        rangedTower.TreeExited += () =>
        {
            if (IsInstanceValid(_tileGrid))
                _tileGrid.Release(cell);
        };

        return rangedTower;
    }

    private void OnEnemyReachedEnd(Enemy enemy)
    {
        _barack?.TakeDamage(1);
    }

    private void OnBarrackDestroyed(Barack barack)
    {
        _barack = null;
        EmitSignal(SignalName.BarrackDestroyed, this);
    }
}