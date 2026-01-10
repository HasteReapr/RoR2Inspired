using Godot;
public partial class BaseActionState : BaseState
{
    protected float attackSpeed = 1f;
    protected float damageStat;
    protected bool crit;


    public bool RollCrit()
    {
        return false;
    }
}
