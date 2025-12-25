using Godot;
using System;

[GlobalClass]
public partial class StateMachine : Node
{
    public struct StateCache
    {
        public readonly AnimationTree animator;
        public readonly MovementController movementCTRL;
        public readonly BaseEntity.Stats entityStats;
        public StateCache(AnimationTree anim, MovementController move, BaseEntity.Stats stats)
        { 
            animator = anim;
            movementCTRL = move;
            entityStats = stats;
        }
    }
    [Export]
    public BaseState MainState;
    [Export]
    public BaseEntity entityBody;
    [Export]
    public MovementController movementController;
    [Export]
    public AnimationTree animator;
    [Export]
    public string machineName;

    public BaseEntity.Stats entityStats;

    public bool ShouldTransitionNextUpdate;

    public StateCache stateCache;

    private BaseState _currentState;
    private BaseState _nextState;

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
        CheckShouldTransition();
        base._Process(delta);
        _currentState.Update(delta);
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        _currentState.PhysicsUpdate(delta);
    }

    public void CheckShouldTransition()
    {
        if (ShouldTransitionNextUpdate)
        {
            TryTransition();
        }
    }

    private void TryTransition()
    {
        if(_nextState != null)
        {
            ShouldTransitionNextUpdate = false;
            SetState(_nextState);
        }
    }

    public void SetNextState(BaseState nextState)
    {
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

    public void SetState(BaseState state)
    {
        _nextState = null;
        state.outer = this;
        _currentState.OnExit();

        _currentState = state;
        _currentState.OnEnter();
    }
}
