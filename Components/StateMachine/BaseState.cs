using Godot;

[GlobalClass]
public partial class BaseState : Node
{
    public enum InterruptPriority
    {
        Any = 0,
        Skill = 1,
        PrioritySkill = 2,
        SpecialSkill = 3,
        Stunned = 4,
    }
    public InterruptPriority priority;
    public StateMachine outer;
    public StateMachine.StateCache cachedInfo;
    protected float age { get; set; }
    protected MovementController movement => outer.movementController;
    protected AnimationTree animator => outer.animator;
    
    public void ClearESM()
    {
        outer = null;
    }
    public virtual void OnEnter() 
    {
        age = 0;
    }
    public virtual void OnExit() 
    {
        outer.ShouldTransitionNextUpdate = true;
        outer.SetNextStateToMain();
        Reset();
    }
    public virtual void Update(double delta)
    {
        age += (float)delta;
    }
    public virtual void PhysicsUpdate(double delta) { }
    public virtual bool CanEnter()
    {
        return true;
    }
    public bool CanInterrupt(InterruptPriority priority)
    {
        return priority > this.priority;
    }
    public void Reset()
    {
        age = 0;
        ClearESM();
    }

    public virtual InterruptPriority GetMinimumInterruptPriority()
    {
        return InterruptPriority.Any;
    }
}
