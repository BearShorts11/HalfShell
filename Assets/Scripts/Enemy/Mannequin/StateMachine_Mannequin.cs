using UnityEngine;
public class StateMachine_Mannequin : StateMachine
{
    public StateMachine_Mannequin(Enemy owner) : base(owner)
    {
    }

    protected override ChaseState ChaseState(Enemy owner)
    {
        return new ChaseState_Mannequin(owner);
    }

    protected override IdleState IdleState(Enemy owner)
    {
        return new IdleState_Mannequin(owner);
    }

    protected override MeleeAttackState MeleeAttackState(Enemy owner)
    {
        return new MeleeAttackState_Mannequin(owner);
    }
}
