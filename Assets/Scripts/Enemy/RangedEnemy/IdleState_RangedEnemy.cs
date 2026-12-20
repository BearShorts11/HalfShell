using UnityEngine;

public class IdleState_RangedEnemy : IdleState
{
    private IHasRangedAttack OwnerRanged;

    public IdleState_RangedEnemy(Enemy owner) : base(owner)
    {
        OwnerRanged = Owner as IHasRangedAttack;
    }

    public override void Update()
    {
        if (Vector3.Distance(Owner.transform.position, Owner.Player.transform.position) <= detectionRange)
        {
            //check if using fire points and has them
            if (OwnerRanged.useFirePoints)
            {
                //go directly to shooting, handles movement to points
                Owner.stateMachine.TransitionTo(Owner.stateMachine._shootState);
            }
            else
            {
                Owner.stateMachine.TransitionTo(Owner.stateMachine._chaseState);
            }
        }
    }

}

