using FMODUnity;
using UnityEngine;

/// <summary>
/// Generic Shooting State
/// </summary>
public class ShootState : State
{
    /// <summary>
    /// Cast owner to RangedEnemy as it gives access to RangedEnemy specific variables
    /// </summary>
    protected RangedEnemy OwnerAsRanged;

    /// <summary>
    /// Cast owner to SniperEnemy as it gives access to SniperEnemy specific variables
    /// </summary>
    protected SniperEnemy OwnerAsSniper;

    /// <summary>
    /// Access to generic range attack properties/variables
    /// </summary>
    protected IHasRangedAttack OwnerRanged;

    /// <summary>
    /// If using fire points, holds the current point enemy is at or pathing to
    /// </summary>
    protected Transform currentPoint;

    /// <summary>
    /// Checks wether or not the enemy has found a new point to navigate to. Avoids continuous checks that leave the enemy stuck bouncing between points. 
    /// </summary>
    protected bool foundNextPoint;

    protected float distFromPlayer;

    public ShootState(Enemy owner)
    {
        this.Owner = owner;
        OwnerAsRanged = owner as RangedEnemy;
        OwnerAsSniper = owner as SniperEnemy;
        OwnerRanged = Owner as IHasRangedAttack;
    }

    public override void Enter()
    {
        if (OwnerRanged != null && OwnerRanged.useFirePoints) GetNearestFirePoint();
    }

    public override void Exit()
    {
        //if (Owner is SniperEnemy) OwnerAsSniper.DisableLaser();
    }

    public override void Update()
    {
        //prevents issue with hitting player when dead?
        if (Owner.Dead)
        {
            Owner.stateMachine.TransitionTo(Owner.stateMachine._deadState);
            return;
        }

        distFromPlayer = Vector3.Distance(Owner.Player.transform.position, Owner.transform.position);

        //behavior
        /*switch (Owner)
        {
            case SniperEnemy:
            case RangedEnemy:
                //state changes
                if (!OwnerAsRanged.useFirePoints && distanceFromPlayer > Owner.attackRange)
                {
                    Owner.stateMachine.TransitionTo(Owner.stateMachine._chaseState);
                    return;
                }
                if (distanceFromPlayer > Owner.detectionRange)
                {
                    Owner.stateMachine.TransitionTo(Owner.stateMachine._idleState);
                    return;
                }

                //logic for moving
                if (distanceFromPlayer <= OwnerAsRanged.tooCloseRange)
                {
                    if (OwnerAsRanged.useFirePoints)
                    {
                        //avoids freezing if it was to try to find a new fire point and it only has one in the list
                        if (OwnerAsRanged.FirePoints.Count == 1) return;

                        //Debug.Log($"found new point {foundNewPoint}");
                        //checks if found a new point yet, avoids continuously finding a new point causing "paralysis"
                        if (!foundNextPoint) FindNewFirePoint();
                    }
                    else
                    { 
                        //Solution from https://discussions.unity.com/t/random-point-within-circle-with-min-max-radius/724904/10
                        Vector3 randomDirection = (Random.insideUnitCircle * Owner.Player.transform.position).normalized;
                        float randomDistance = Random.Range(OwnerAsRanged.tooCloseRange, OwnerAsRanged.maxDistanceFromPlayer);
                        Vector3 point = Owner.Player.transform.position + randomDirection * randomDistance;

                        Owner.agent.SetDestination(point);


                    }
                }

                //shooting timer
                if (Time.time >= OwnerAsRanged.nextTimeToFire)
                {
                    //OwnerAsRanged.nextTimeToFire = Time.time + OwnerAsRanged.fireRate;
                    if (Owner is SniperEnemy)
                    {
                        if (!OwnerAsSniper.hasLOS) { OwnerAsSniper.nextTimeToFire += Time.deltaTime; }
                        else
                            OwnerAsRanged.nextTimeToFire = Time.time + ((OwnerAsSniper.setFireRate) + OwnerAsSniper.prefireTime);
                    }
                    else
                    { 
                        OwnerAsRanged.nextTimeToFire = Time.time + Random.Range(OwnerAsRanged.minFireRate, OwnerAsRanged.maxFireRate);
                    }

                    if (!OwnerAsRanged.hasLOS) return;

                    Owner.Shoot();
                }

                if (Owner is SniperEnemy)
                    OwnerAsSniper.transform.LookAt(OwnerAsSniper.aimPos);
                else
                    Owner.transform.LookAt(Owner.Player.transform);

            break;

            case Juggernaut:
                Owner.Shoot();
                Owner.stateMachine.TransitionTo(Owner.stateMachine._chaseState);
                break;
            default:
                //no movement- for sniper
                break;
        }*/

        //state changes
        if (!OwnerRanged.useFirePoints && distFromPlayer > Owner.attackRange)
        {
            Owner.stateMachine.TransitionTo(Owner.stateMachine._chaseState);
            return;
        }
        if (distFromPlayer > Owner.detectionRange)
        {
            Owner.stateMachine.TransitionTo(Owner.stateMachine._idleState);
            return;
        }

        //logic for moving
        if (distFromPlayer <= OwnerRanged.tooCloseRange)
        {
            if (OwnerRanged.useFirePoints)
            {
                //avoids freezing if it was to try to find a new fire point and it only has one in the list
                if (OwnerRanged.FirePoints.Count == 1) return;

                //Debug.Log($"found new point {foundNewPoint}");
                //checks if found a new point yet, avoids continuously finding a new point causing "paralysis"
                if (!foundNextPoint) FindNewFirePoint();
            }
            else
            {
                //Solution from https://discussions.unity.com/t/random-point-within-circle-with-min-max-radius/724904/10
                Vector3 randomDirection = (Random.insideUnitCircle * Owner.Player.transform.position).normalized;
                float randomDistance = Random.Range(OwnerRanged.tooCloseRange, OwnerRanged.maxDistanceFromPlayer);
                Vector3 point = Owner.Player.transform.position + randomDirection * randomDistance;

                Owner.agent.SetDestination(point);
            }
        }

        //shooting timer
        if (Time.time >= OwnerRanged.nextTimeToFire)
        {
            UpdateNextFireTime();

            //OwnerAsRanged.nextTimeToFire = Time.time + OwnerAsRanged.fireRate;
            /*
            if (Owner is SniperEnemy)
            {
                if (!OwnerAsSniper.hasLOS) { OwnerAsSniper.nextTimeToFire += Time.deltaTime; }
                else
                    OwnerAsRanged.nextTimeToFire = Time.time + ((OwnerAsSniper.setFireRate) + OwnerAsSniper.prefireTime);
            }
            else
            {   // Note: This line of code now resides in the Ranged Enemy class.
                OwnerAsRanged.nextTimeToFire = Time.time + Random.Range(OwnerAsRanged.minFireRate, OwnerAsRanged.maxFireRate);
            }
            */

            //OwnerRanged.nextTimeToFire = Time.time + GetNextFireTime();

            if (!OwnerRanged.hasLOS) return;

            Owner.Shoot();
        }

        /*
        if (Owner is SniperEnemy)
            OwnerAsSniper.transform.LookAt(OwnerAsSniper.aimPos);
        else
            Owner.transform.LookAt(Owner.Player.transform);
        */
        Owner.transform.LookAt(Target());
    }

    // Empty, use when enemy has a shooting sequence or something in their code
    protected virtual void UpdateNextFireTime()
    {
        
    }

    protected virtual Vector3 Target()
    {
        return Owner.Player.transform.position;
    }

    /// <summary>
    /// Finds a random fire point and navigates to it
    /// </summary>
    private void FindNewFirePoint()
    {
        if (OwnerRanged.FirePoints.Count == 1) return;

        Transform newPoint = OwnerRanged.FirePoints[Random.Range(0, OwnerRanged.FirePoints.Count)];
        //makes sure new point is not the same one that the enemy is currently at
        while (newPoint.position == currentPoint.position)
        {
            newPoint = OwnerRanged.FirePoints[Random.Range(0, OwnerRanged.FirePoints.Count)];
        }
        //Debug.Log($"found new point: {newPoint.name}");
        currentPoint = newPoint;
        foundNextPoint = true; //found a new point
        //navigate to cover
        NavigateToCover();
    }

    /// <summary>
    /// Navigates enemy navmesh agent to current point
    /// </summary>
    private void NavigateToCover()
    {
        if (currentPoint is null) return;
        
        //now that the enemy is moving away from the last point, it has not found a new next point to move to
        foundNextPoint = false;

        if (Vector3.Distance(Owner.transform.position, currentPoint.position) <= 3f)
        {
            //Debug.Log("at point");
            return;
        }

        //Debug.Log("Navigating to point");
        Owner.agent.SetDestination(currentPoint.position);
    }

    /// <summary>
    /// Gets the nearest fire point and navigates to it
    /// </summary>
    private void GetNearestFirePoint()
    {
        //Debug.Log("Finding nearest point");

        int index = 0;
        float currentClosest = Vector3.Distance(Owner.transform.position, OwnerRanged.FirePoints[0].position);
        for (int i = 1; i < OwnerRanged.FirePoints.Count; i++)
        {
            if (OwnerRanged.FirePoints[i] is null)
            {
                //won't let you choose a null point/empty space in the list
                Debug.Log("ERROR: fill up your shooting points list (empty/null space)");
                continue;
            }

            float currDistance = Vector3.Distance(Owner.transform.position, OwnerRanged.FirePoints[i].position);
            if (currDistance < currentClosest)
            {
                index = i;
                currentClosest = currDistance;
            }
        }
        currentPoint = OwnerRanged.FirePoints[index];
        NavigateToCover();
    }
}
