using UnityEngine;
public class ChaseState_Juggernaut : ChaseState
{
    Juggernaut OwnerJuggernaut;
    public ChaseState_Juggernaut(Enemy owner) : base(owner)
    {
        OwnerJuggernaut = Owner as Juggernaut;
    }

    public override void Enter()
    {
        base.Enter();

        OwnerJuggernaut.SetNextRangedAttackTime();
    }

    protected override bool AfterAttack()
    {
        if (OwnerJuggernaut.nextTimeToRangedAttack <= Time.time)
        {
            Owner.stateMachine.TransitionTo(Owner.stateMachine._shootState);
            return true;
        }
        return base.AfterAttack();
    }
}
