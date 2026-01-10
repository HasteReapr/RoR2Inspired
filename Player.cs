using Godot;
using SkillStates;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public partial class Player : BaseEntity
{
    //The entity class and player class are kind of just holders for information.
    [Export]
    public AnimationTree AnimTree;
    [Export]
    internal EntityStateMachine ESM;
    [Export]
    public InventoryUi InventoryUIElement;
    [Export]
    public Area3D _area3D;
    [Export]
    public Sprite2D mouseSprite;

    public Item MouseItem = null;

    public bool WeaponEquipped;
    public bool AbilityEquipped;

    public override void _Ready()
    {
        base._Ready();

        WeaponEquipped = false;
        AbilityEquipped = false;

        if (InputBank == null)
        {
            GD.PrintErr($"You must define an Input Bank! {nameof(InputController)}");
            return;
        }
        if (AnimTree == null)
        {
            GD.PrintErr($"You must define an AnimationTree! {nameof(AnimationTree)}");
            return;
        }
        if (ESM == null)
        {
            GD.PrintErr($"You must define a EntityStateMachine! {nameof(EntityStateMachine)}");
            return;
        }
        if (InventoryUIElement == null)
        {
            GD.PrintErr($"You must define a InventoryUIElement! {nameof(InventoryUi)}");
            return;
        }

        _area3D.AreaEntered += _area3D_AreaEntered;

        InventoryUIElement.SetGearSlotOwners(this);

        for(int x = 0; x < inventory.Length; x++)
        {
            InventoryUIElement.SetInventorySlotOwner(x, this);
        }

        for (int x = 0; x < activeItems.Length; x++)
        {
            InventoryUIElement.SetActiveSlotOwner(x, this);
        }
    }

    private void _area3D_AreaEntered(Area3D area)
    {
        if (area is Item)
        {
            Item itemCollected = area as Item;

            TryAddToInventory(itemCollected);

            itemCollected.TryPickup();
        }

        if(area is Hitbox)
        {
            GD.Print("Hitboxin'");
        }
    }

    public override void _Process(double delta)
    {
        base._Process(delta);

        if (Input.IsActionJustPressed("Inventory"))
        {
            InventoryUIElement.ToggleInventory();
        }

        if (Input.IsActionJustPressed("(DEBUG)_Action"))
        {
            
        }

        RenderMouseItem();

        UpdateInventorySprites();
    }

    public void UpdateInventorySprites()
    {
        //InventoryUIElement.SetGearSprites(weapon:weapon?.menuSprite, ability:ability?.menuSprite, armor:armor?.menuSprite);
        if(weapon != null)
        {
            InventoryUIElement.SetGearSprites(weaponSprite : weapon.menuSprite);
        }

        for(int x = 0; x < inventory.Length; x++)
        {
            if (inventory[x] == null)
            {
                InventoryUIElement.SetInventorySprite(x);
                continue;
            }

            InventoryUIElement.SetInventorySprite(x, inventory[x].menuSprite, inventory[x].currentStack);
        }

        for (int x = 0; x < activeItems.Length; x++)
        {
            if (activeItems[x] == null)
            {
                InventoryUIElement.SetActiveSprite(x);
                continue;
            }

            InventoryUIElement.SetActiveSprite(x, activeItems[x].menuSprite, activeItems[x].currentStack);
        }
    }

    public void RenderMouseItem()
    {
        mouseSprite.Visible = (MouseItem != null);
        mouseSprite.Position = GetViewport().GetMousePosition();

        if (MouseItem == null) return;

        mouseSprite.Texture = MouseItem.menuSprite;
    }
}
