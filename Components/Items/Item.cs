using Godot;
using System;

[GlobalClass]
public partial class Item : Area3D
{
    [Export]
    public string ItemName;
    public int Type;
    [Export] 
    public bool canStack;
    [Export]
    public int maxStack;
    [Export]
    public MeshInstance3D worldMesh;
    [Export]
    //public Sprite2D menuSprite;
    public Texture2D menuSprite;
    public int currentStack = 1;
    

    public override void _Ready()
    {
        base._Ready();
    }

    public void TryPickup()
    {
        QueueFree();
    }

    public enum ItemType
    {
        none = 0, //can go in the main inventory
        buffing = 1, //can go in the inventory that affects the player 
        weapon = 2, //can go in the weapon slot
        ability = 3, // can go in the utility slot
        armor = 4, // can go in the armor slot
    }

    public override string ToString()
    {
        return "ItemName " + ItemName + " Type " + Type + " canStack" + canStack + " maxStack " + maxStack + " currentStack " + currentStack;
    }
}
