using Godot;
using SkillStates;
using System;
using System.Collections.Generic;

public partial class Player : BaseEntity
{
    //The entity class and player class are kind of just holders for information.
    [Export]
    public Sprite2D mouseSprite;
    [Export]
    public InventoryUi InventoryUIElement;

    public Item MouseItem = null;

    public override void _Ready()
    {
        base._Ready();

        ShouldUpdateWeapon = false;
        ShouldUpdateAbility = false;

        if (InventoryUIElement == null)
        {
            GD.PrintErr($"You must define a InventoryUIElement! {nameof(InventoryUi)}");
            return;
        }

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

    public override void _area3D_AreaEntered(Area3D area)
    {
        //we call base, otherwise we wouldn't be able to collide with hitboxes
        base._area3D_AreaEntered(area);
        
        if (area is Item)
        {
            Item itemCollected = area as Item;

            TryAddToInventory(itemCollected);

            itemCollected.TryPickup();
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
