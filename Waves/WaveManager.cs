using Godot;
using Godot.Collections;


public partial class WaveManager : Node
{
    [Signal] public delegate void WaveStartedEventHandler(int waveNumber);
    [Signal] public delegate void WaveClearedEventHandler(int waveNumber);
    [Signal] public delegate void AllWavesClearedEventHandler();
    [Signal] public delegate void EnemyKilledEventHandler(int reward);

    [Export] private Array<WaveData> _waves = new();
    [Export] private PackedScene _enemyScene;
    [Export] private float _spawnDuration = 30f;

    private Timer _spawnTimer;
    private Timer _durationTimer;
    private Lane[] _lanes;
    private WaveData _currentWave;
    private int _waveIndex = -1;
    private int _aliveEnemies;
    private bool _isSpawning;

    public bool CanStartWave =>
        !_isSpawning && _aliveEnemies == 0 && _waveIndex + 1 < _waves.Count;
    public float SpawnTimeLeft => (float)_durationTimer.TimeLeft;
    public float SpawnDuration => _spawnDuration;

    public override void _Ready()
    {
        _spawnTimer = GetNode<Timer>("SpawnTimer");
        _durationTimer = GetNode<Timer>("DurationTimer");

        _spawnTimer.Timeout += SpawnEnemy;
        _durationTimer.Timeout += StopSpawning;
    }

    public void Initialize(Lane[] lanes)
    {
        _lanes = lanes;
    }

    public void StartNextWave()
    {
        if (!CanStartWave)
            return;

        _waveIndex++;
        _currentWave = _waves[_waveIndex];
        _isSpawning = true;

        _spawnTimer.WaitTime = _currentWave.SpawnInterval;
        _spawnTimer.Start();

        _durationTimer.WaitTime = _spawnDuration;
        _durationTimer.Start();

        EmitSignal(SignalName.WaveStarted, _waveIndex + 1);
        SpawnEnemy();
    }

    public void Stop()
    {
        StopSpawning();
        _durationTimer.Stop();
    }

    private void SpawnEnemy()
    {
        var types = _currentWave.EnemyTypes;

        Lane lane = _lanes[GD.RandRange(0, _lanes.Length - 1)];
        EnemyStats stats = types[GD.RandRange(0, types.Count - 1)];
        Enemy enemy = lane.SpawnEnemy(_enemyScene, stats);

        _aliveEnemies++;
        enemy.TreeExited += OnEnemyRemoved;
        enemy.Died += OnEnemyDied;
    }

    private void StopSpawning()
    {
        _isSpawning = false;
        _spawnTimer.Stop();
    }

    private void OnEnemyRemoved()
    {
        _aliveEnemies--;

        if (_isSpawning || _aliveEnemies > 0)
            return;

        EmitSignal(SignalName.WaveCleared, _waveIndex + 1);

        if (_waveIndex + 1 >= _waves.Count)
            EmitSignal(SignalName.AllWavesCleared);
    }
    private void OnEnemyDied(Enemy enemy)
    {
        EmitSignal(SignalName.EnemyKilled, enemy.Stats.Reward);
    }
    
}
