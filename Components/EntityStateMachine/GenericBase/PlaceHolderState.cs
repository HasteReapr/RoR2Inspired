using Godot;
using System;

namespace SkillStates 
{ 
    internal partial class PlaceHolderState : EntityState
    {
        public override void OnEnter()
        {
            base.OnEnter();
            GD.Print("Entered Placeholder 1");
        }

        public override void Update(double delta)
        {
            base.Update(delta);

            if (Input.IsActionJustPressed("Primary"))
            {
                GD.Print("Primary state pressed");
                machine.SetNextState(new PlaceHolderState2());
            }
        }
    }

    internal partial class PlaceHolderState2 : EntityState
    {
        public override void OnEnter()
        {
            base.OnEnter();
            GD.Print("Transitioned into placeholder 2");
        }
    }
}
