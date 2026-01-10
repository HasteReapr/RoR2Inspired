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
        //[Export]
        public EntityState PrimarySkill;
        //[Export]
        public EntityState SecondarySkill;
        //[Export]
        public EntityState SpecialSkill;
        public Player outer;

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

            UpdateWeaponStates();
            UpdateAbilityState();

            InputBank.primary.hasPressBeenClaimed = false;
            InputBank.secondary.hasPressBeenClaimed = false;
            InputBank.special.hasPressBeenClaimed = false;
        }

        public override void Update(double delta)
        {
            base.Update(delta);

            Vector2 facingDir = new Vector2(Velocity.X, Velocity.Z);
            facingDir = facingDir.Normalized();
            AnimationTree.Set("parameters/Run/blend_position", new Vector2(0, facingDir.Length()));
            AnimationTree.Set("parameters/AscendDescend/blend_position", Velocity.Normalized().Y);

            if (outer.WeaponEquipped)
            {
                outer.WeaponEquipped = false;
                UpdateWeaponStates();
            }
            if (outer.AbilityEquipped)
            {
                outer.AbilityEquipped = false;
                UpdateAbilityState();
            }

            ParseInputs();
            MovementComp.PerformInputs(InputBank);
            SetLookAngle();
        }

        public void UpdateWeaponStates()
        {
            if (outer.weapon == null)
            {
                PrimarySkill = InstantiateState(typeof(UnloadedState));
                SecondarySkill = InstantiateState(typeof(UnloadedState));
                return;
            }

            if (outer.weapon.PrimaryState != null)
            {
                PrimarySkill = InstantiateState(ref outer.weapon.PrimaryState);
            }
            else
            {
                PrimarySkill = InstantiateState(typeof(UnloadedState));
            }
            if (outer.weapon.SecondaryState != null)
            {
                SecondarySkill = InstantiateState(ref outer.weapon.SecondaryState);
            }
            else
            {
                SecondarySkill = InstantiateState(typeof(UnloadedState));
            }
        }

        public void UpdateAbilityState()
        {
            if (outer.ability == null)
            {
                SpecialSkill = InstantiateState(typeof(UnloadedState));
                return;
            }

            if (outer.ability.UseState != null)
            {
                SpecialSkill = InstantiateState(ref outer.ability.UseState);
            }
            else
            {
                SpecialSkill = InstantiateState(typeof(UnloadedState));
            }
        }

        public override void PhysicsUpdate(double delta)
        {
            base.PhysicsUpdate(delta);

            float accel = CalculateAcceleration();

            float x = Mathf.Lerp(outer.Velocity.X, MovementComp.Velocity.X, accel);
            float y = Mathf.Lerp(outer.Velocity.Y, MovementComp.Velocity.Y, accel);
            float z = Mathf.Lerp(outer.Velocity.Z, MovementComp.Velocity.Z, accel);


            outer.Velocity = new Vector3(x, y, z);

            outer.Velocity += MovementComp.AddVelocity;

            outer.MoveAndSlide();

            MovementComp.Grounded = outer.IsOnFloor();
        }

        public void ParseInputs()
        {
            InputBank.CheckPlayerInputs();
            //If we have the inventory open we don't wanna be doing any of the calculations below because that would be weird and bad
            if (outer.InventoryUIElement.open) return;

            if ((InputBank.primary.justPressed || 
                (InputBank.primary.down && !InputBank.primary.hasPressBeenClaimed))
                && PrimarySkill != null)
            {
                if (!machine.CanInterruptState(PrimarySkill.GetStatePriority())) return;

                machine.SetNextState(PrimarySkill);
                InputBank.primary.hasPressBeenClaimed = true;
            }
            if ((InputBank.secondary.justPressed ||
                (InputBank.secondary.down && !InputBank.secondary.hasPressBeenClaimed))
                && SecondarySkill != null)
            {
                if (!machine.CanInterruptState(SecondarySkill.GetStatePriority())) return;

                machine.SetNextState(SecondarySkill);
                InputBank.secondary.hasPressBeenClaimed = true;
            }
            if ((InputBank.special.justPressed ||
                (InputBank.special.down && !InputBank.special.hasPressBeenClaimed)) && SpecialSkill != null)
            {
                if (!machine.CanInterruptState(SpecialSkill.GetStatePriority())) return;

                InputBank.special.hasPressBeenClaimed = true;
                machine.SetNextState(SpecialSkill);
            }
        }

        public void SetLookAngle()
        {
            //In the future make this either change between the current point direction, or the last velocity direction.
            WishLookAngle = Vector3.Forward.SignedAngleTo(MovementComp.LastVelocity * -1, Vector3.Up);

            LookAngle = Mathf.LerpAngle(LookAngle, WishLookAngle, 0.1f);

            outer.GetNode<Node3D>(outer.Stats.PathToModel).GlobalRotation = new Vector3(0, LookAngle, 0);
        }

        //Gets the current acceleration based on the move speed stat.
        public float CalculateAcceleration()
        {
            float accel_per_speed = outer.Stats.Acceleration / 2;
            float accel = outer.Stats.Acceleration;
            return accel + (accel_per_speed * outer.BaseStats.MoveSpeedStat);
        }

        public override void OnLeave()
        {
            base.OnLeave();
        }
    }
}