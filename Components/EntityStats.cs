using Godot;

[GlobalClass]
public partial class EntityStats : Resource
{
    [Export]
    public float RunMoveSpeed = 60;
    [Export]
    public float CrouchMoveSpeed = 20.0f;
    [Export]
    public float DashForce = 8f;
    [Export]
    public float AirDashForce = 12;
    [Export]
    public float JumpForce = 20.0f;
    [Export(PropertyHint.Range, "1,4,1,or_greater")]
    public int MaxJumps = 1;
    [Export]
    public float AirControlMultiplier = 7f;
    [Export]
    /// The weight in the lerp function.
    public float Acceleration = 0.05f;
    [Export]
    public float DashDecay = 0.05f;
    [Export]
    public float DashCooldown = 0.75f;
    [Export]
    public float BaseLifeStat = 150;
    [Export]
    public float BaseManaStat = 200;
    [Export]
    public float BaseDefenseStat = 10;
    [Export]
    public float BaseSpeedStat = 1;
    [Export]
    public float BaseAttackStat = 10;
    [Export]
    public float BaseAttackSpeedStat = 1;
    [Export]
    public float BaseVitalityStat = 5f;
    [Export]
    public float BaseWisdomStat = 5f;
    [Export]
    public string PathToModel;
}
