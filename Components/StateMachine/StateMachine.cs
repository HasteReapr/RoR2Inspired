using Godot;
using System;

[GlobalClass]
public partial class StateMachine : Node
{
    public struct StateCache
    {
        public readonly AnimationTree animator;
        public readonly MovementController movementCTRL;
        public readonly BaseEntity.Statistics entityStats;
        public StateCache(AnimationTree anim, MovementController move, BaseEntity.Statistics stats)
        { 
            animator = anim;
            movementCTRL = move;
            entityStats = stats;
        }
    }

    [Export]
    public BaseMain MainState;
    [Export]
    public BaseEntity entityBody;
    [Export]
    public MovementController movementController;
    [Export]
    public AnimationTree animator;
    [Export]
    public string machineName;

    public BaseEntity.Statistics entityStats;

    public StateCache stateCache;

    private BaseState _currentState;
    private BaseState _nextState;

    public delegate void ModifyNextStateDelegate(StateMachine entityStateMachine, ref BaseState newNextState);

    public ModifyNextStateDelegate nextStateModifier;

    public override void _Ready()
    {
        if(MainState == null)
        {
            GD.PrintErr("Main state was null!");
            return;
        }

        _currentState = MainState;
        stateCache = new StateCache();
        _currentState.cachedInfo = stateCache;
    }

    public override void _Process(double delta)
    {
        TryTransition();
        base._Process(delta);
        _currentState.Update(delta);
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        _currentState.PhysicsUpdate(delta);
    }

    private void TryTransition()
    {
        if(HasPendingState())
        {
            SetState(ref _nextState);
        }
    }

    public void SetNextState(BaseState nextState)
    {
        //GD.Print("Setting next state");
        nextStateModifier?.Invoke(this, ref nextState);
        _nextState = nextState;
    }

    public void SetNextStateToMain()
    {
        SetNextState(MainState);
    }

    public bool HasPendingState()
    {
        return _nextState != null;
    }

    public void SetState(ref BaseState state)
    {
        _nextState = null;
        state.outer = this;
        _currentState.OnExit();

        _currentState = state;
        _currentState.OnEnter();
    }
}
