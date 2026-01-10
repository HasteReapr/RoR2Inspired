using System;
using Godot;
using SkillStates;

internal partial class EmptyWeaponState : EntityState
{
    float duration = 0.05f;
    public override void OnEnter()
    {
        
    }

    public override void Update(double delta)
    {
        base.Update(delta);

        if(age >= duration)
        {
            machine.SetNextStateToMain();
        }
    }
}

internal partial class EmptyAbilityState : EntityState
{
    float duration = 0.05f;
    public override void OnEnter()
    {

    }

    public override void Update(double delta)
    {
        base.Update(delta);

        if (age >= duration)
        {
            machine.SetNextStateToMain();
        }
    }
}