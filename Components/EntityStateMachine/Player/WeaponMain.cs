using Godot;
using System;
using System.Diagnostics.Metrics;

namespace SkillStates
{
    internal partial class WeaponMain : GenericMain
    {
        public override void OnEnter()
        {
            base.OnEnter();
        }

        public override void Update(double delta)
        {
            base.Update(delta);
            ParseInputs();
        }

        public override void PhysicsUpdate(double delta)
        {
            base.PhysicsUpdate(delta);
        }

        public void ParseInputs()
        {
            //This only runs if we have are a player, otherwise we wont try to check for the inventory thing
            if (outer is Player player)
            {
                if (player.InventoryUIElement.open)
                    return;
            }

            //Primary checks
            if ((InputBank.primary.justPressed ||
                (InputBank.primary.down && !InputBank.primary.hasPressBeenClaimed))
                && outer.PrimarySkill != null)
            {
                if (!machine.CanInterruptState(outer.PrimarySkill.GetStatePriority())) return;

                machine.SetNextState(outer.PrimarySkill);
                InputBank.primary.hasPressBeenClaimed = true;
            }

            //Secondary Checks
            if ((InputBank.secondary.justPressed ||
                (InputBank.secondary.down && !InputBank.secondary.hasPressBeenClaimed))
                && outer.SecondarySkill != null)
            {
                if (!machine.CanInterruptState(outer.SecondarySkill.GetStatePriority())) return;

                machine.SetNextState(outer.SecondarySkill);
                InputBank.secondary.hasPressBeenClaimed = true;
            }

            //Ability Checks
            if ((InputBank.special.justPressed ||
                (InputBank.special.down && !InputBank.special.hasPressBeenClaimed)) && outer.SpecialSkill != null)
            {
                if (!machine.CanInterruptState(outer.SpecialSkill.GetStatePriority())) return;

                InputBank.special.hasPressBeenClaimed = true;
                machine.SetNextState(outer.SpecialSkill);
            }
        }

        public override void OnLeave()
        {
            base.OnLeave();
        }
    }
}