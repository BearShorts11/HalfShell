using UnityEngine;
public class MeleeAttackState_Mannequin : MeleeAttackState
{
    MannequinEnemy OwnerMannequin;
    public MeleeAttackState_Mannequin(Enemy owner) : base(owner)
    {
        OwnerMannequin = Owner as MannequinEnemy;
    }

    public override void Enter()
    {
        base.Enter();
        if (Owner.agent.isOnNavMesh) Owner.agent.isStopped = true;
    }

    protected override bool CanAttack()
    {
        return OwnerMannequin.isEngaging;
    }
}
