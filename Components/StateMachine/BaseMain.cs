using Godot;
using System.Runtime.InteropServices;

[GlobalClass]
public partial class BaseMain : BaseState
{
    public struct Skills
    {
        public SkillState primary;
        public SkillState secondary;
        public SkillState special;
    }

    [Export]
    public InputController InputBank;
    [Export]
    public MovementController MovementComp;
    [Export]
    public AnimationTree AnimationTree;
    [Export]
    public StateMachine EntityStateMachine;
    [Export]
    public SkillState PrimarySkill;
    [Export]
    public SkillState SecondarySkill;
    [Export]
    public SkillState SpecialSkill;

    public Skills skills = new Skills();

    public Vector3 Velocity;
    public Vector2 AimDirection;

    public override void _Ready()
    {
        base._Ready();
        skills.primary = new SkillState(EntityStateMachine);
        skills.secondary = new SkillState(EntityStateMachine);
        skills.special = new SkillState(EntityStateMachine);
    }

    public override void OnEnter()
    {
        base.OnEnter();
    }

    public override void Update(double delta)
    {
        base.Update(delta);

        Vector2 facingDir = new Vector2(Velocity.X, Velocity.Z);
        facingDir = facingDir.Normalized();
        AnimationTree.Set("parameters/Run/blend_position", new Vector2(0, facingDir.Length()));
        AnimationTree.Set("parameters/AscendDescend/blend_position", Velocity.Normalized().Y);
    }

    public override void OnExit()
    {
        base.OnExit();
    }
}