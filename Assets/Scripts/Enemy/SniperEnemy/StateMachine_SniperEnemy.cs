using UnityEngine;

public class StateMachine_SniperEnemy : StateMachine
{
    public StateMachine_SniperEnemy(Enemy owner) : base(owner)
    {
    }

    protected override ShootState ShootState(Enemy owner)
    {
        return new ShootState_SniperEnemy(owner);
    }

    protected override ChaseState ChaseState(Enemy owner)
    {
        return new ChaseState_RangedEnemy(owner);
    }

    protected override IdleState IdleState(Enemy owner)
    {
        return new IdleState_RangedEnemy(owner);
    }

    protected override CooldownState CooldownState(Enemy owner)
    {
        return new CooldownState_None(owner);
    }
}
