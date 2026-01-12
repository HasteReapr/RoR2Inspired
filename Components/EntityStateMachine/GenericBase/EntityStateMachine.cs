using Godot;
using System;
using System.Collections.Generic;

namespace SkillStates
{
    [GlobalClass]
    internal partial class EntityStateMachine : Node
    {
        public struct Components
        {
            public InputController inputBank;
            public MovementController movementComp;
            public AnimationTree animationTree;
            public BaseEntity owner;
            public Node world;
        }
        private EntityState _nextState;

        [Export]
        public string MachineName;

        public delegate void ModifyNextStateDelegate(EntityStateMachine machine, ref EntityState newNextState);

        /// <summary>
        /// This is the state the platyer will spawn in with.
        /// </summary>
        [Export]
        public ExportableEntityState initialState = new ExportableEntityState(typeof(PlaceHolderState));

        /// <summary>
        /// This is the state the machine will try to return to by default when exiting another state.
        /// </summary>
        [Export]
        public ExportableEntityState mainState;

        public ModifyNextStateDelegate nextStateModifier;
        public EntityState currentState;
        public Components components;

        public void SetNextState(EntityState newState)
        {
            nextStateModifier?.Invoke(this, ref newState);
            _nextState = newState;
        }

        public void SetNextStateToMain()
        {
            SetNextState(InstantiateState(ref mainState));
        }

        public bool StatePending()
        {
            return _nextState != null;
        }

        public bool InMainState()
        {
            if (currentState != null)
            {
                return currentState.GetType() == mainState.GetType();
            }
            return false;
        }

        public void SetState(EntityState newState)
        {
            _nextState = null;
            newState.machine = this;
            currentState.ModifyNextState(newState);
            currentState.OnLeave();
            currentState = newState;
            currentState.OnEnter();
        }

        public override void _Ready()
        {
            base._Ready();
            currentState = InstantiateState(ref initialState);
            currentState.machine = this;

            BaseEntity _owner = GetParent<BaseEntity>();

            components.inputBank = _owner.GetNode<InputController>("Components/InputController");
            components.movementComp = _owner.GetNode<MovementController>("Components/MovementController");
            components.animationTree = _owner.GetNode<AnimationTree>("Model/AnimationTree");
            components.world = _owner.world;
            components.owner = _owner;

            currentState.OnEnter();
        }

        public override void _Process(double delta)
        {
            components.inputBank.CheckPlayerInputs();
            base._Process(delta);
            ManagedUpdate(delta);
        }

        public override void _PhysicsProcess(double delta)
        {
            base._PhysicsProcess(delta);
            currentState.PhysicsUpdate(delta);
        }

        public void ManagedUpdate(double delta)
        {
            currentState.Update(delta);
            if (StatePending())
            {
                TryStateTransition();
            }
        }

        public bool CanInterruptState(StatePriority priority)
        {
            return (_nextState ?? currentState).GetStatePriority() <= priority;
        }

        private void TryStateTransition()
        {
            if(_nextState != null)
            {
                SetState(_nextState);
            }
        }

        public static EntityState InstantiateState(Type stateType)
        {
            if(stateType != null && stateType.IsSubclassOf(typeof(EntityState)))
            {
                return Activator.CreateInstance(stateType) as EntityState;
            }
            return null;
        }

        public static EntityState InstantiateState(ref ExportableEntityState stateType)
        {
            return InstantiateState(stateType.stateType);
        }
    }
}
