using Godot;

[GlobalClass]
public partial class SkillInformation : Resource
{
    [Export]
    public string SkillName = "Default"; // Name of the skill
    [Export]
    public string SkillDescription = "Lorem Ipsum"; // Description of the skill
    [Export]
    public int ConsumedStock = 1;
    [Export]
    public int MaxStock = 1; // When to stop generating stocks
    [Export]
    public int StockRecovery = 1; // How many stocks is regenerated after the stopwatch elapses
    [Export]
    public int BaseStocks = 1; // How many stocks to spawn with
    [Export]
    public float RechargeRate = 0.0f; // The default recharge rate of the skill

    public int CurrentStock = 0; // How many stocks currently available
    public float RechargeStopwatch; // The recharge timer
}