using Godot;

public partial class Hud : CanvasLayer
{
    private Label _coinsLabel;
    private Label _waveLabel;
    private ProgressBar _timeBar;
    private Tween _barTween;
    private WaveManager _waveManager;

    public override void _Ready()
    {
        _coinsLabel = GetNode<Label>("Bar/CoinsLabel");
        _waveLabel = GetNode<Label>("Bar/WaveLabel");
        _timeBar = GetNode<ProgressBar>("Bar/TimeBar");
    }

    public void Initialize(CurrencyManager currency, WaveManager waveManager)
    {
        _waveManager = waveManager;

        currency.CoinsChanged += SetCoins;
        SetCoins(currency.CurrentCoins);

        waveManager.WaveStarted += OnWaveStarted;
    }

    private void SetCoins(int coins)
    {
        _coinsLabel.Text = $"Coins: {coins}";
    }

    private void OnWaveStarted(int waveNumber)
    {
        _waveLabel.Text = $"Wave: {waveNumber}";

        if (_barTween != null)
            _barTween.Kill();

        _timeBar.Value = 0;
        _barTween = CreateTween();
        _barTween.TweenProperty(_timeBar, "value", 1.0, _waveManager.SpawnDuration);
    }
}