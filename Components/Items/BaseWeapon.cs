using Godot;
using System;

[GlobalClass]
public partial class BaseWeapon : Item
{
    [Export]
    public ExportableEntityState PrimaryState;
    [Export]
    public ExportableEntityState SecondaryState;
}
