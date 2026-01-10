using Godot;
using System;

[GlobalClass]
public partial class MovementController : Node
{
    public bool Use_Gravity = true;
    public bool Grounded = true;

    /// <summary>
    /// Information we get from the player when we make it in the editor.
    /// </summary>
    private float _RunMoveSpeed = 6;
    private float _CrouchMoveSpeed = 3.5f;
    private float _DashForce = 8;
    private float _AirdashForce = 12;
    private float _JumpForce = 20;
    public int MaxJumps = 1;
    public int JumpCount = 1;
    private float _AirControlMultiplier = 7f;
    private float _MaxSpeed = 6;

    private Vector3 _groundCheckPos;
    private float _groundCheckRadius = 0.25f;
    private float _maxClimbAngle = 30f;
    private float _DashDecay = 0.5f;

    /// <summary>
    /// Variables used for the movement calculation.
    /// </summary>
    private float _XMovement, _ZMovement, _WishSpeed, _MayJump = 1; //Can not jump. 
    private Vector3 _wishDir;
    private bool _WishJump = false;
    private bool _WishDash = false;
    private float _DashCooldown = 1.5f;
    private float _DashStopwatch = 0;
    private bool _CanDash = true;

    private float _CurrentMoveSpeed;
    private BaseEntity.Statistics _Stats;
    private Vector3 startScale;

    // Get the gravity from the project settings to be synced with RigidBody nodes.
    public float gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();
    // When jumping gravity scale is set to 0, and lerps to 1.5 so the jump is curved.
    private float _GravityScale = 1;
    private float _MaxGravityScale = 3f;

    public Vector3 Velocity = new Vector3(0, 0, 0);
    public Vector3 AddVelocity = new Vector3(0, 0, 0);
    public Vector3 LastVelocity;
    public Vector3 MoveDirection = new Vector3(0, 0, 0);
    public float LookAngle = 0f;

    public void Initialize(float runSpeed, float crouchSpeed, float dashForce, float airDashForce, float jumpForce, int maxJumps, float airControlMultiplier, float dashDecay, float dashCooldown, BaseEntity.Statistics stats)
    {
        _RunMoveSpeed = runSpeed;
        _MaxSpeed = runSpeed;
        _CrouchMoveSpeed = crouchSpeed;
        _DashForce = dashForce;
        _AirdashForce = airDashForce;
        _AirControlMultiplier = airControlMultiplier;
        _JumpForce = jumpForce;
        MaxJumps = maxJumps;
        _AirControlMultiplier = airControlMultiplier;
        _DashDecay = dashDecay;
        _DashCooldown = dashCooldown;
        _Stats = stats;
    }

    public override void _Ready()
    {
        base._Ready();
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        Jump();
        _DashStopwatch -= (float)delta;
        _CanDash = _DashStopwatch < 0;
        if(_CanDash) Dash();

        if (Velocity.Length() > 0.3f)
            LastVelocity = Velocity;

        if (Grounded)
            JumpCount = 0;
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);

        AddVelocity = AddVelocity.Lerp(Vector3.Zero, _DashDecay);

        CalculateGroundedVelocity(delta);

        //Velocity *= 1 - (float)delta * _Drag;
    }

    public void PerformInputs(InputController inputs)
    {
        _XMovement = inputs.xMovement;
        _ZMovement = inputs.zMovement;
        _WishJump = inputs.jump.justPressed;
        _CurrentMoveSpeed = inputs.crouch.down ? _CrouchMoveSpeed : _RunMoveSpeed;
        _WishDash = inputs.dash.justPressed;
    }

    private void Accelerate(Vector3 wishDir, float wishSpeed, double delta)
    {
        float currentSpeed = Velocity.Dot(wishDir);
        float addedSpeed = wishSpeed - currentSpeed;

        if (addedSpeed < 0) return;
        float accelerationSpeed = addedSpeed * (float)delta * wishSpeed;
        if (accelerationSpeed > addedSpeed) accelerationSpeed = addedSpeed;

        //Clamp the speed at an absolute max, to prevent it from ever getting to high.
        if(accelerationSpeed > _MaxSpeed)
            accelerationSpeed = _MaxSpeed;

        Velocity = accelerationSpeed * wishDir;

        if (Grounded) return;
        Velocity -= new Vector3(0, gravity * (float)delta, 0);
    }

    private void Jump()
    {
        if (!_WishJump || JumpCount > MaxJumps) return;
        JumpCount++;
        Grounded = false;
        Vector3 jumpDir = new Vector3(0, _JumpForce, 0);
        Velocity += jumpDir;
        _WishJump = false;
    }

    private void Dash()
    {
        if (!_WishDash || (!Grounded && JumpCount > MaxJumps)) return;
        
        _DashStopwatch = _DashCooldown;
        JumpCount++; // Add to the jumps as well bc dashing and jumping both use the same resource
        Vector3 wishDashDir = new Vector3(_XMovement, 0, _ZMovement);
        float _DashSpeed = Grounded ? _DashForce : _AirdashForce;
        wishDashDir *= _DashSpeed;
        AddVelocity = wishDashDir;
        _WishDash = false;
    }

    private void CalculateGroundedVelocity(double delta)
    {
        //if (!Grounded) return;
        _wishDir = new Vector3(_XMovement, 0, _ZMovement);
        _wishDir = _wishDir.Normalized();

        _WishSpeed = _wishDir.Length();
        _WishSpeed *= _CurrentMoveSpeed * _Stats.MoveSpeedStat;

        Accelerate(_wishDir, _WishSpeed, delta);
    }

    private void CalculateAerialVelocity(double delta)
    {
        _wishDir = new Vector3(_XMovement, 0, _ZMovement);

        _WishSpeed = _wishDir.Length();
        _WishSpeed *= _AirControlMultiplier;

        _wishDir.Normalized();

        Accelerate(_wishDir, _WishSpeed, delta);
    }
}
