using Godot;

[GlobalClass]
public partial class EmptySkill : BaseState
{
    public float BaseDuration = 0.1f;
    public float duration;
    public override void OnEnter()
    {
        base.OnEnter();
        duration = BaseDuration / cachedInfo.entityStats.AttackSpeedStat;
        GD.Print("Nothing is equipped.");
    }

    public override void Update(double delta)
    {
        base.Update(delta);
        if (age >= BaseDuration)
        {
            outer.SetNextStateToMain();
        }
    }

    public override void OnExit()
    {
        base.OnExit();
    }
}
