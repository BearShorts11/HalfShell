using UnityEngine;

public class ChaseState_Mannequin : ChaseState
{
    private MannequinEnemy OwnerMannequin;
    
    public ChaseState_Mannequin(Enemy owner) : base(owner)
    {
        OwnerMannequin = Owner as MannequinEnemy;
    }

    public override void Enter()
    {
        base.Enter();

        if (OwnerMannequin.goal == MannequinEnemy.Goal.GetWeapon)
        {
            if (!OwnerMannequin.nearWeapon)
                destination = OwnerMannequin.FindNearestWeapon().transform.position;
        }
    }

    protected override void HandleDestination()
    {
        base.HandleDestination();

        if (OwnerMannequin.goal == MannequinEnemy.Goal.GetWeapon)
        {
            if (destination != OwnerMannequin.nearWeapon.transform.position)
            {
                destination = OwnerMannequin.nearWeapon.transform.position;
            }
            if ((Owner.transform.position - destination).magnitude <= Mathf.Pow(OwnerMannequin.nearWeapon.pickupRange, 2))
            {
                OwnerMannequin.GrabWeapon(OwnerMannequin.nearWeapon);
            }
        }
    }

    protected override void DoAttack()
    {
        if (OwnerMannequin.isEngaging)
            Owner.stateMachine.TransitionTo(Owner.stateMachine._meleeAttackState);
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
