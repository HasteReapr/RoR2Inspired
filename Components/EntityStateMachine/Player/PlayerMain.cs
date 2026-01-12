using Godot;
using System;

namespace SkillStates
{
    internal partial class PlayerMain : GenericMain
    {
        public override void OnEnter()
        {
            base.OnEnter();
        }

        public override void Update(double delta)
        {
            base.Update(delta);

            MovementComp.PerformInputs(InputBank);
            CalculateLookAngle();
        }

        public override void PhysicsUpdate(double delta)
        {
            base.PhysicsUpdate(delta);
        }

        public override void OnLeave()
        {
            base.OnLeave();
        }
    }
}