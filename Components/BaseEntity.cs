using Godot;
using System;

public partial class BaseEntity : CharacterBody3D
{
    public struct Stats
    {
        public float LifeStat;
        public float ManaStat;
        public float AttackStat;
        public float MoveSpeedStat;
        public float AttackSpeedStat;
        public float DefenseStat;
        public float VitalityStat;
        public float WisdomStat;
    }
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
    public MovementController MovementComp;
    [Export]
    public InputController InputBank;
    [Export]
    public string PathToModel;

    public Stats EntityStats;

    // Get the gravity from the project settings to be synced with RigidBody nodes.
    public float gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();

    public float LookAngle = 0f;
    public float WishLookAngle = 0f;

    public override void _Ready()
    {
        EntityStats = new Stats();
        EntityStats.LifeStat = BaseLifeStat;
        EntityStats.ManaStat = BaseManaStat;
        EntityStats.MoveSpeedStat = BaseSpeedStat;
        EntityStats.DefenseStat = BaseDefenseStat;
        EntityStats.AttackStat = BaseAttackStat;
        EntityStats.AttackSpeedStat = BaseAttackSpeedStat;
        EntityStats.VitalityStat = BaseVitalityStat;
        EntityStats.WisdomStat = BaseWisdomStat;

        if (MovementComp == null)
        {
            GD.PrintErr($"You must define a movement component in this entity! {nameof(MovementController)}");
            return;
        }
        else
        {
            //If we have the movement component we initialize its data, since the data set from the editor will never change this is okay.
            MovementComp.Initialize(RunMoveSpeed, CrouchMoveSpeed, DashForce, AirDashForce, JumpForce, MaxJumps, AirControlMultiplier, DashDecay, DashCooldown, EntityStats);
        }
        if(PathToModel == null)
        {
            GD.PrintErr("You must provide a path to the model!");
            return;
        }
    }

    public override void _Process(double delta)
    {
        base._Process(delta);

        //In the future make this either change between the current point direction, or the last velocity direction.
        WishLookAngle = Vector3.Forward.SignedAngleTo(MovementComp.LastVelocity * -1, Vector3.Up);

        LookAngle = Mathf.LerpAngle(LookAngle, WishLookAngle, 0.1f);

        GetNode<Node3D>(PathToModel).GlobalRotation = new Vector3(0, LookAngle, 0);
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        float accel = CalculateAcceleration();

        float x = Mathf.Lerp(Velocity.X, MovementComp.Velocity.X, accel);
        float y = Mathf.Lerp(Velocity.Y, MovementComp.Velocity.Y, accel);
        float z = Mathf.Lerp(Velocity.Z, MovementComp.Velocity.Z, accel);

        
        Velocity = new Vector3(x, y, z);
        
        Velocity += MovementComp.AddVelocity;
        
        MoveAndSlide();

        MovementComp.Grounded = IsOnFloor();
    }

    //Gets the current acceleration based on the move speed stat.
    public float CalculateAcceleration()
    {
        float accel_per_speed = Acceleration/2;
        float accel = Acceleration;
        return accel + (accel_per_speed * EntityStats.MoveSpeedStat);
    }
}
