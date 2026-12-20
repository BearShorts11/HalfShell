using UnityEngine;
public class ShootState_Juggernaut : ShootState
{
    public ShootState_Juggernaut(Enemy owner) : base(owner)
    {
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

        Owner.Shoot();
        Owner.stateMachine.TransitionTo(Owner.stateMachine._chaseState);
    }
}
