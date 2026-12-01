using Godot;
using System.Linq;

public partial class Level : Node2D
{
	[Signal] public delegate void GameOverEventHandler();

	[Export] private PackedScene _rangedTowerScene;
	[Export] private int _destroyedBarracksToLose = 2;
	[Export] private int _rangedTowerCost = 50;
	[Export] private int _startingCoins = 150;

	private Lane[] _lanes;
	private WaveManager _waveManager;
	private int _destroyedBarracks;
	private bool _isGameOver;
	private CurrencyManager _currency;

	public override void _Ready()
	{
		_lanes = GetNode("Lanes").GetChildren().OfType<Lane>().ToArray();
		_waveManager = GetNode<WaveManager>("WaveManager");
		_currency = GetNode<CurrencyManager>("CurrencyManager");
		GetNode<Hud>("Hud").Initialize(_currency, _waveManager);
		
		_currency.Initialize(_startingCoins);
		_waveManager.Initialize(_lanes);
		_waveManager.EnemyKilled += _currency.AddCoins;

		foreach (Lane lane in _lanes)
			lane.BarrackDestroyed += OnBarrackDestroyed;
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (_isGameOver)
			return;

		if (@event.IsActionPressed("start_wave") && !@event.IsEcho())
		{
			_waveManager.StartNextWave();
			return;
		}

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

				if (!_currency.CanAfford(_rangedTowerCost))
				{
					GD.Print("Not enough coins");
					return;
				}

				if (lane.PlaceRangedTower(_rangedTowerScene, mouse) != null)
					_currency.SpendCoins(_rangedTowerCost);
				break;
			}
		}
	}

	private void OnBarrackDestroyed(Lane lane)
	{
		_destroyedBarracks++;

		if (_destroyedBarracks < _destroyedBarracksToLose)
			return;

		_isGameOver = true;
		_waveManager.Stop();
		GD.Print("Game over");
		EmitSignal(SignalName.GameOver);
	}
}
