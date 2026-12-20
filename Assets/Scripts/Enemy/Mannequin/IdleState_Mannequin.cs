using UnityEngine;

public class IdleState_Mannequin : IdleState
{
    /// <summary>
    /// Cast owner to MannequinEnemy as it gives access to MannequinEnemy specific variables
    /// </summary>
    MannequinEnemy OwnerMannequin;
    public IdleState_Mannequin(Enemy owner) : base(owner)
    {
        OwnerMannequin = Owner as MannequinEnemy;
    }

    public override void Enter()
    {
        base.Enter();
        if (OwnerMannequin != null)
        {
            OwnerMannequin.lookComponent.SetLookSpeed(OwnerMannequin.lookComponent.defaultLookSpeed * 2f);
            OwnerMannequin.lookComponent.DisableLooking();
        }
    }
}
