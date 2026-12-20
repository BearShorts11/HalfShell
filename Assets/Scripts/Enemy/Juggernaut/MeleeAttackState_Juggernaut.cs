using UnityEngine;
public class MeleeAttackState_Juggernaut : MeleeAttackState
{
    Juggernaut ownerJuggernaut;

    public MeleeAttackState_Juggernaut(Enemy owner) : base(owner)
    {
        ownerJuggernaut = Owner as Juggernaut;
    }

    public override void Enter()
    {
        base.Enter();

        if (ownerJuggernaut is not null)
        {
            ownerJuggernaut.soundEvents.PlaySoundAttached(ownerJuggernaut.meleeSwingSound);
        }
    }

    public override void Update()
    {
        base.Update();

        //melee basic never stop chasing, juggernaut can switch to his ranged attack
        if (Vector3.Distance(Owner.transform.position, Owner.Player.transform.position) > Owner.attackRange)
        {
            Owner.stateMachine.TransitionTo(Owner.stateMachine._chaseState);
        }
    }
}
