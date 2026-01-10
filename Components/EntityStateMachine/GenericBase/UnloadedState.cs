using Godot;

namespace SkillStates
{
    internal partial class UnloadedState : EntityState
    {
        public override void OnEnter()
        {
            base.OnEnter();
            GD.Print("Entering unloaded state.");
        }

        public override void Update(double delta)
        {
            base.Update(delta);
            machine.SetNextStateToMain();
        }
    }
}