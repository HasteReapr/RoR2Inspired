using Godot;
using System;

namespace SkillStates
{
    internal partial class EntityState : Node
    {
        public EntityStateMachine machine;

        protected float age { get; set; }

        public virtual void ModifyNextState(EntityState nextState) { }

        public void ClearESM()
        {
            machine = null;
        }

        public EntityState()
        {

        }

        public virtual void OnEnter() { }
        public virtual void OnLeave() { }
        public virtual void Update(double delta) { age += (float)delta; }
        public virtual void PhysicsUpdate(double delta) { }
        public virtual double GetDeltaTime()
        {
            return 0;
        }

        public StatePriority GetStatePriority()
        {
            return StatePriority.Any;
        }

        public void Reset()
        {
            ClearESM();
            age = 0;
        }
    }
}
