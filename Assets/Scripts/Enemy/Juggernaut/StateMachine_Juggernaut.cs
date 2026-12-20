using UnityEngine;

public class StateMachine_Juggernaut : StateMachine
{
    public StateMachine_Juggernaut(Enemy owner) : base(owner)
    {
    }

    protected override ChaseState ChaseState(Enemy owner)
    {
        return new ChaseState_Juggernaut(owner);
    }

    protected override MeleeAttackState MeleeAttackState(Enemy owner)
    {
        return new MeleeAttackState_Juggernaut(owner);
    }

    protected override ShootState ShootState(Enemy owner)
    {
        return new ShootState_Juggernaut(owner);
    }
}
