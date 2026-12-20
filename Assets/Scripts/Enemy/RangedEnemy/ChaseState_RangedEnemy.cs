using UnityEngine;

public class ChaseState_RangedEnemy : ChaseState
{
    public ChaseState_RangedEnemy(Enemy owner) : base(owner)
    {
    }

    protected override void DoAttack()
    {
        Owner.stateMachine.TransitionTo(Owner.stateMachine._shootState);
    }

    protected override bool AfterAttack()
    {
        if (distanceFromPlayer > Owner.detectionRange && !Owner.AlwaysChase)
        {
            Owner.stateMachine.TransitionTo(Owner.stateMachine._idleState);
            return true;
        }
        return base.AfterAttack();
    }
}
