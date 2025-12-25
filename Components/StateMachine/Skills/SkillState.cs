using Godot;
using Microsoft.VisualBasic;

[GlobalClass]
//This isn't the actual skill for the state, this is just the cooldown information
public partial class SkillState : Node
{
    [Export]
    public string SkillName = "Default Name";
    [Export]
    public string SkillDescription = "Default Description";
    [Export]
    public int ConsumedStock = 1;

    [Export]
    public int MaxStock = 1;
    [Export]
    public int StockRecovery = 1;
    [Export]
    public int BaseStocks = 1;
    [Export]
    public float RechargeRate = 5;

    [Export]
    public BaseState ActivationState;

    public StateMachine StateMachine;
    
    public float RechargeStopwatch = 0;
    public int CurrentStock = 1;

    public SkillState() { }

    public SkillState(StateMachine machine)
    {
        StateMachine = machine;
    }

    public override void _Ready()
    {
        base._Ready();

        if (ActivationState == null)
        {
            GD.PrintErr($"You must define an activation state! {ActivationState}");
        }
    }

    public override void _Process(double delta)
    {
        RecoverStocks(delta);
    }

    public void RecoverStocks(double delta)
    {
        //If we are already at or above max stocks, we do not need to continue calculating any of this.
        if (CurrentStock >= MaxStock) return;

        RechargeStopwatch -= (float)delta;

        if (RechargeStopwatch <= 0)
        {
            CurrentStock += StockRecovery;
            RechargeStopwatch = RechargeRate;
        }
    }

    public void ConsumeStock(int StockToConsume)
    {
        if (CurrentStock - StockToConsume < 0) return;
        CurrentStock -= StockToConsume;
    }

    public bool CanExecuteSkill()
    {
        return CurrentStock >= ConsumedStock;
    }

    public void ExecuteSkill()
    {
        ConsumeStock(ConsumedStock);

        StateMachine.SetNextState(ActivationState);
    }
}