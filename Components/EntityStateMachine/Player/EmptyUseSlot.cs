using System;
using Godot;
using SkillStates;

internal partial class EmptyWeaponState : EntityState
{
    float duration = 0.1f;
    public override void OnEnter()
    {
        PackedScene labelScene = GD.Load<PackedScene>("res://UI/invalid_weapon_label.tscn");

        Node label = labelScene.Instantiate();

        Node world = machine.components.world;

        GD.Print($"Is label null {label == null}");
        GD.Print($"Is world null {world == null}");

        //world.AddChild(label);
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