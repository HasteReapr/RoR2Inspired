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
    
    public float RechargeStopwatch = 0;
    public int CurrentStock = 1;

    public SkillState() { }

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
        RechargeStopwatch += (float)delta;

        if (RechargeStopwatch >= RechargeRate)
        {
            RechargeStopwatch = 0;
            if(CurrentStock < MaxStock)
            {
                CurrentStock += StockRecovery;
                
            }
        }
    }

    public void ConsumeStock(int StockToConsume)
    {
        if (CurrentStock - StockToConsume < 0) 
            return;

        CurrentStock -= StockToConsume;
    }

    public bool CanExecuteSkill()
    {
        return CurrentStock >= ConsumedStock;
    }

    public void ExecuteSkill(ref StateMachine esm)
    {
        //GD.Print("Trying to execute skill");
        ConsumeStock(ConsumedStock);

        esm.SetNextState(ActivationState);
    }
}