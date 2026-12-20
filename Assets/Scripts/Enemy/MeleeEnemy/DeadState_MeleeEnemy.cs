using UnityEngine;

public class DeadState_MeleeEnemy : DeadState
{
    public DeadState_MeleeEnemy(Enemy owner) : base(owner)
    {
    }

    public override void Enter()
    {
        base.Enter();

        Owner.GetComponent<CapsuleCollider>().enabled = false;
        if (Owner.GetComponent<BoxCollider>() != null) Owner.GetComponent<BoxCollider>().enabled = false;
    }

}
