using Godot;
using System.Linq;

public partial class Level : Node2D
{
    [Signal]
    public delegate void GameOverEventHandler();

    [Export] private PackedScene _enemyScene;
    [Export] private PackedScene _rangedTowerScene;
    [Export] private int _destroyedBarracksToLose = 2;

    private Lane[] _lanes;
    private int _destroyedBarracks;
    private bool _isGameOver;

    public override void _Ready()
    {
        _lanes = GetNode("Lanes").GetChildren().OfType<Lane>().ToArray();

        foreach (Lane lane in _lanes)
        {
            lane.BarrackDestroyed += OnBarrackDestroyed;
            lane.SpawnEnemy(_enemyScene);
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (_isGameOver)
            return;

        if (@event is InputEventMouseMotion)
        {
            Vector2 mouse = GetGlobalMousePosition();
            foreach (Lane lane in _lanes)
                lane.HoverAt(mouse);
        }
        else if (@event is InputEventMouseButton button
                 && button.Pressed
                 && button.ButtonIndex == MouseButton.Right)
        {
            Vector2 mouse = GetGlobalMousePosition();
            foreach (Lane lane in _lanes)
            {
                if (!lane.ContainsPoint(mouse))
                    continue;

                lane.PlaceRangedTower(_rangedTowerScene, mouse);
                break;
            }
        }
    }

    private void OnBarrackDestroyed(Lane lane)
    {
        _destroyedBarracks++;

        if (_isGameOver || _destroyedBarracks < _destroyedBarracksToLose)
            return;

        _isGameOver = true;
        GD.Print("Game over");
        EmitSignal(SignalName.GameOver);
    }
}