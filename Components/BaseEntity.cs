using Godot;
using Godot.Collections;
using System;
using System.Linq;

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
    public EntityStats Stats;

    public BaseWeapon weapon;
    public BaseAbility ability;
    public BaseArmor armor;
    public Item[] activeItems = new Item[8];
    public Item[] inventory = new Item[16];
    public Statistics BaseStats;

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
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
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
