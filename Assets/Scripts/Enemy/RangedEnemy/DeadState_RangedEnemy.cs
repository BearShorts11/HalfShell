using UnityEngine;

public class DeadState_RangedEnemy : DeadState
{
    private RangedEnemy OwnerRanged;

    public DeadState_RangedEnemy(Enemy owner) : base(owner)
    {
        OwnerRanged = Owner as RangedEnemy;
    }

    public override void Enter()
    {
        base.Enter();

        if ((OwnerRanged).AllowSlugDrops == false) return;

        //Slug s = new Slug();
        if (Owner.Player.GetComponent<PlayerShooting>().AmmoCounts[ShellBase.ShellType.Slug]
            <= Slug.MaxHolding / 5)
        {
            GameObject ammoBox = Owner.RecursiveFindChild(Owner.transform, "Small Ammo RB").gameObject;
            if (ammoBox != null)
            {
                ammoBox.transform.parent = null;
                ammoBox.SetActive(true);
            }
        }
    }
}

