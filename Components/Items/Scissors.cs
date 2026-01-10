using System;
using Godot;
using SkillStates;

internal partial class ScissorsPrimary : EntityState
{
    public float duration = 0.05f;
    public override void OnEnter()
    {
        base.OnEnter();
        GD.Print("Entered scissors primary");
    }

    public override void Update(double delta)
    {
        base.Update(delta);

        if(age >= duration)
            machine.SetNextStateToMain();
    }
}

internal partial class ScissorsSecondary : EntityState
{
    public float duration = 0.1f;
    public override void OnEnter()
    {
        base.OnEnter();
        GD.Print("Entered scissors secondary");
    }

    public override void Update(double delta)
    {
        base.Update(delta);
        if(age >= duration)
            machine.SetNextStateToMain();
    }
}