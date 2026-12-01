using Godot;

public partial class CurrencyManager : Node
{
    [Signal] public delegate void CoinsChangedEventHandler(int coins);
    
    public int CurrentCoins { get; private set; }

    public void Initialize(int startingCoins)
    {
        CurrentCoins = startingCoins;
        EmitSignal(SignalName.CoinsChanged, CurrentCoins);
    }

    public bool CanAfford(int amount) => amount <= CurrentCoins;

    public bool SpendCoins(int amount)
    {
        if (!CanAfford(amount))
            return false;

        CurrentCoins -= amount;
        EmitSignal(SignalName.CoinsChanged, CurrentCoins);
        return true;
    }

    public void AddCoins(int amount)
    {
        CurrentCoins += amount;
        EmitSignal(SignalName.CoinsChanged, CurrentCoins);
    }
}