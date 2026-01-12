using Godot;
using System;

[GlobalClass]
public partial class PlayerIdle : BaseMain
{
    public override void _Ready()
    {
        base._Ready();
    }
    public override void OnEnter()
    {
        base.OnEnter();
    }

    public override void Update(double delta)
    {
        base.Update(delta);
        GatherInputs();
        PerfomInputActions();
    }
    public override void PhysicsUpdate(double delta)
    {
        base.PhysicsUpdate(delta);
    }

    public override void OnExit()
    {
        base.OnExit();
    }

    private void PerfomInputActions()
    {
        if (InputBank.primary.justPressed)
        {
            TryUseSkill(ref skills.primary, ref InputBank.primary);
        }
        if (InputBank.secondary.justPressed)
        {
            TryUseSkill(ref skills.secondary, ref InputBank.secondary);
        }
        if (InputBank.special.justPressed)
        {
            TryUseSkill(ref skills.special, ref InputBank.special);
        }

        if (InputBank.primary.justReleased) InputBank.primary.hasPressBeenClaimed = false;
        if (InputBank.secondary.justReleased) InputBank.secondary.hasPressBeenClaimed = false;
        if (InputBank.special.justReleased) InputBank.special.hasPressBeenClaimed = false;
    }

    public void GatherInputs()
    {
        InputBank.CheckPlayerInputs();
        MovementComp.PerformInputs(InputBank);
    }

    public void TryUseSkill(ref SkillState skill, ref InputController.InputState inputState)
    {
        //GD.Print("Trying to use a skill");
        //GD.Print($"Button down {inputState.down}");
        //GD.Print($"Skill is null {skill == null}");
        //GD.Print($"Is press claimed {inputState.hasPressBeenClaimed}");
        //GD.Print($"Can execute {skill.CanExecuteSkill()}");
        if(inputState.down 
            && skill != null 
            && !inputState.hasPressBeenClaimed
            && skill.CanExecuteSkill())
        {
            //GD.Print("Skill is able to execute");
            skill.ExecuteSkill(ref EntityStateMachine);
            inputState.hasPressBeenClaimed = true;
        }
    }
}
