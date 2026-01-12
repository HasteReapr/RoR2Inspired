using Godot;
using Godot.Collections;
using SkillStates;
using System;
using System.Linq;
using System.Reflection.PortableExecutable;
using static SkillStates.EntityStateMachine;

public partial class BaseEntity : CharacterBody3D
{
    public struct Statistics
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
    public MovementController MovementComp;
    [Export]
    public InputController InputBank;
    [Export]
    public AnimationTree AnimTree;
    [Export]
    public Area3D Hitbox;
    [Export]
    public EntityStats Stats;

    public BaseWeapon weapon;
    public BaseAbility ability;
    public BaseArmor armor;
    public Item[] activeItems = new Item[8];
    public Item[] inventory = new Item[16];
    public Statistics BaseStats;
    public Node world;

    internal Dictionary<string, EntityStateMachine> EntityStateMachineList;

    [Export]
    internal ExportableEntityState ExportablePrimary = null;
    [Export]
    internal ExportableEntityState ExportableSecondary = null;
    [Export]
    internal ExportableEntityState ExportableSpecial = null;

    internal EntityState PrimarySkill;
    internal EntityState SecondarySkill;
    internal EntityState SpecialSkill;

    public bool ShouldUpdateWeapon;
    public bool ShouldUpdateAbility;

    // Get the gravity from the project settings to be synced with RigidBody nodes.
    public float gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();

    public override void _Ready()
    {
        BaseStats = new Statistics();
        BaseStats.LifeStat = Stats.BaseLifeStat;
        BaseStats.ManaStat = Stats.BaseManaStat;
        BaseStats.MoveSpeedStat = Stats.BaseSpeedStat;
        BaseStats.DefenseStat = Stats.BaseDefenseStat;
        BaseStats.AttackStat = Stats.BaseAttackStat;
        BaseStats.AttackSpeedStat = Stats.BaseAttackSpeedStat;
        BaseStats.VitalityStat = Stats.BaseVitalityStat;
        BaseStats.WisdomStat = Stats.BaseWisdomStat;

        world = GetTree().Root.GetNode<Node3D>("World");

        //Initialize Primary
        if (ExportablePrimary == null)
            PrimarySkill = InstantiateState(typeof(UnloadedState));
        else
            PrimarySkill = InstantiateState(ref ExportablePrimary);
        //Initialize Secondary
        if (ExportableSecondary == null)
            SecondarySkill = InstantiateState(typeof(UnloadedState));
        else
            SecondarySkill = InstantiateState(ref ExportableSecondary);
        //Initialize Special
        if (ExportableSpecial == null)
            SpecialSkill = InstantiateState(typeof(UnloadedState));
        else
            SpecialSkill = InstantiateState(ref ExportableSpecial);

            EntityStateMachineList = new Dictionary<string, EntityStateMachine>();

        //Get all our state machines and add them to a list
        foreach(Node node in GetChildren())
        {
            if (node is not EntityStateMachine machine) continue;

            EntityStateMachineList.Add(machine.MachineName, machine);
        }

        if (MovementComp == null)
        {
            GD.PrintErr($"You must define a movement component in this entity! {nameof(MovementController)}");
            return;
        }
        else
        {
            //If we have the movement component we initialize its data, since the data set from the editor will never change this is okay.
            MovementComp.Initialize(Stats.RunMoveSpeed, Stats.CrouchMoveSpeed, Stats.DashForce, Stats.AirDashForce, Stats.JumpForce, Stats.MaxJumps, Stats.AirControlMultiplier, Stats.DashDecay, Stats.DashCooldown, BaseStats);
        }
        if (Stats.PathToModel == null)
        {
            GD.PrintErr("You must provide a path to the model!");
            return;
        }
        if (AnimTree == null)
        {
            GD.PrintErr($"You must define an AnimationTree! {nameof(AnimationTree)}");
            return;
        }
        if (InputBank == null)
        {
            GD.PrintErr($"You must define an Input Bank! {nameof(InputController)}");
            return;
        }

        Hitbox.AreaEntered += _area3D_AreaEntered;
    }

    public virtual void _area3D_AreaEntered(Area3D area)
    {
        //Do base hitbox calculations here, but the item stuff needs to be done in the player
        if (area is Hitbox)
        {
            GD.Print("Hitboxin'");
        }
    }

    public override void _Process(double delta)
    {
        base._Process(delta);

        if (ShouldUpdateWeapon)
        {
            ShouldUpdateWeapon = false;
            UpdateWeaponStates();
        }
        if (ShouldUpdateAbility)
        {
            ShouldUpdateAbility = false;
            UpdateAbilityState();
        }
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
    public void UpdateWeaponStates()
    {
        if (weapon == null)
        {
            PrimarySkill = InstantiateState(typeof(EmptyWeaponState));
            SecondarySkill = InstantiateState(typeof(EmptyWeaponState));
            return;
        }

        PrimarySkill = InstantiateState(ref weapon.PrimaryState);

        if (weapon.SecondaryState != null)
            SecondarySkill = InstantiateState(ref weapon.SecondaryState);
        else
            SecondarySkill = InstantiateState(typeof(EmptyWeaponState));
    }

    public void UpdateAbilityState()
    {
        if (ability == null)
        {
            SpecialSkill = InstantiateState(typeof(UnloadedState));
            return;
        }

        if (ability.UseState != null)
            SpecialSkill = InstantiateState(ref ability.UseState);
        else
            SpecialSkill = InstantiateState(typeof(UnloadedState));
    }


    //Gets the current acceleration based on the move speed stat.
    public float CalculateAcceleration()
    {
        float accel_per_speed = Stats.Acceleration / 2;
        float accel = Stats.Acceleration;
        return accel + (accel_per_speed * BaseStats.MoveSpeedStat);
    }

    public void TryAddToInventory(Item item)
    {
        //We make a duplicate of the item because it gets deleted when we pick up the item.
        Item itemToAdd;

        if (item is BaseWeapon weapon)
        {
            itemToAdd = new BaseWeapon
            {
                ItemName = weapon.ItemName,
                Type = weapon.Type,
                canStack = weapon.canStack,
                currentStack = weapon.currentStack,
                maxStack = weapon.maxStack,
                menuSprite = weapon.menuSprite,
                worldMesh = weapon.worldMesh,
                PrimaryState = weapon.PrimaryState,
                SecondaryState = weapon.SecondaryState,
            };
        }
        else if (item is BaseAbility ability)
        {
            itemToAdd = new BaseAbility
            {
                ItemName = ability.ItemName,
                Type = ability.Type,
                canStack = ability.canStack,
                currentStack = ability.currentStack,
                maxStack = ability.maxStack,
                menuSprite = ability.menuSprite,
                worldMesh = ability.worldMesh,
                UseState = ability.UseState
            };
        }
        else
        {
             itemToAdd = new Item
             {
                 ItemName = item.ItemName,
                 Type = item.Type,
                 canStack = item.canStack,
                 currentStack = item.currentStack,
                 maxStack = item.maxStack,
                 menuSprite = item.menuSprite,
                 worldMesh = item.worldMesh,
             };
        }

        foreach (var slot in inventory)
        {
            //First we need to iterate over all of the items, and check that there's no other valid slots before enter into the first empty slot
            if (slot == null || slot.ItemName != itemToAdd.ItemName) continue;

            if (slot.canStack && slot.currentStack < slot.maxStack)
            {
                if (slot.currentStack + itemToAdd.currentStack > slot.maxStack)
                {
                    //we need to check for empty slots, and divy up the stack for the next step
                }
                slot.currentStack += itemToAdd.currentStack;
                //we were able to sucessfully add the item to the stack, we cancel out of here
                return;
            }
        }

        //This should theoretically only run if the above fails
        for(int x = 0; x < inventory.Length; x++)
        {
            if(inventory[x] == null)
            {
                inventory[x] = itemToAdd;
                return;
            }
        }
    }
}
