using Godot;
using System;
using static InputController;
using static SkillStates.EntityStateMachine;

namespace SkillStates
{
    [GlobalClass]
    internal partial class GenericMain : EntityState
    {
        //[Export]
        public InputController InputBank;
        //[Export]
        public MovementController MovementComp;
        //[Export]
        public AnimationTree AnimationTree;
        public BaseEntity outer;

        public Vector3 Velocity;
        public Vector2 AimDirection;

        public float LookAngle = 0f;
        public float WishLookAngle = 0f;

        public override void OnEnter()
        {
            base.OnEnter();
            InputBank = machine.components.inputBank;
            MovementComp = machine.components.movementComp;
            AnimationTree = machine.components.animationTree;
            outer = machine.components.owner;

            InputBank.primary.hasPressBeenClaimed = false;
            InputBank.secondary.hasPressBeenClaimed = false;
            InputBank.special.hasPressBeenClaimed = false;
        }

        public override void Update(double delta)
        {
            base.Update(delta);

            //Vector2 facingDir = new Vector2(Velocity.X, Velocity.Z);
            //facingDir = facingDir.Normalized();
            //AnimationTree.Set("parameters/Run/blend_position", new Vector2(0, facingDir.Length()));
            //AnimationTree.Set("parameters/AscendDescend/blend_position", Velocity.Normalized().Y);
        }

        public override void PhysicsUpdate(double delta)
        {
            base.PhysicsUpdate(delta);
        }

        public void CalculateLookAngle()
        {
            //In the future make this either change between the current point direction, or the last velocity direction.
            WishLookAngle = Vector3.Forward.SignedAngleTo(MovementComp.LastVelocity * -1, Vector3.Up);

            LookAngle = Mathf.LerpAngle(LookAngle, WishLookAngle, 0.1f);

            SetLookAngle(LookAngle);
        }

        public void SetLookAngle(float _lookAngle)
        {
            outer.GetNode<Node3D>(outer.Stats.PathToModel).GlobalRotation = new Vector3(0, _lookAngle, 0);
        }

        public override void OnLeave()
        {
            base.OnLeave();
        }
    }
}