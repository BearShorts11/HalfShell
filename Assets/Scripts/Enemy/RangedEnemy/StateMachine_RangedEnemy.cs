using UnityEngine;

public class StateMachine_RangedEnemy : StateMachine
{
    public StateMachine_RangedEnemy(Enemy owner) : base(owner)
    {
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
