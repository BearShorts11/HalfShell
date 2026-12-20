using UnityEngine;

/// <summary>
/// Handles enemy idling behavior: state where the enemy does nothing until the player is within range of the enemy
/// </summary>
public class IdleState : State
{
    protected float detectionRange;
    /// <summary>
    /// Cast owner to MannequinEnemy as it gives access to MannequinEnemy specific variables
    /// </summary>
    private MannequinEnemy OwnerAsMannequin;

    public IdleState(Enemy owner)
    {
        this.Owner = owner;
        this.detectionRange = owner.detectionRange;
        //OwnerAsMannequin = Owner as MannequinEnemy;
    }

    public override void Enter()
    {
        this.detectionRange = Owner.detectionRange;
        /*if (OwnerAsMannequin != null)
        {
            OwnerAsMannequin.lookComponent.SetLookSpeed(OwnerAsMannequin.lookComponent.defaultLookSpeed * 2f);
            OwnerAsMannequin.lookComponent.DisableLooking();
        }*/
    }


    public override void Update()
    {
        if (Vector3.Distance(Owner.transform.position, Owner.Player.transform.position) <= detectionRange)
        {
            //can do this, or can create subtypes of Idle class that specify a different next path
            //I think this is fine for pathing if the next path has the same behavior but if not the next other state should subclass a specified behavior for a specific enemy
            //ex. JuggernautChaseState vs. ChaseState would have different behaviors, but pathing to that can be done in this switch/case structure
            /* switch (Owner)
             {
                 case RangedEnemy:
                     //check if using fire points and has them
                     if ((Owner as RangedEnemy).UseFirePoints)
                     {
                         //go directly to shooting, handles movement to points
                         Owner.stateMachine.TransitionTo(Owner.stateMachine._shootState);
                     }
                     else
                     { 
                         Owner.stateMachine.TransitionTo(Owner.stateMachine._chaseState);
                     }
                     break;
                 default:
                     //default case is Melee behavior
                     Owner.stateMachine.TransitionTo(Owner.stateMachine._chaseState);
                     break;
             }*/

            Owner.stateMachine.TransitionTo(Owner.stateMachine._chaseState);
        }
    }

    public override void Exit()
    {

    }
}
