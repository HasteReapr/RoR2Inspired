using Godot;

[GlobalClass]
public partial class Hurtbox : Area3D
{
    [Export]
    Health healthComponent;

    public override void _Ready()
    {
        AreaEntered += Hurtbox_AreaEntered;
    }

    private void Hurtbox_AreaEntered(Area3D area)
    {
        if (area is not Hitbox || area == null) return;

        Hitbox hb = area as Hitbox;

    }
}
