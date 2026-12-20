using UnityEngine;

public class ShootState_SniperEnemy : ShootState
{
    private SniperEnemy OwnerSniper;

    public ShootState_SniperEnemy(Enemy owner) : base(owner)
    {
        OwnerSniper = Owner as SniperEnemy;
    }

    public override void Exit()
    {
        if (OwnerSniper) OwnerAsSniper.DisableLaser();
    }

    protected override void UpdateNextFireTime()
    {
        OwnerSniper.UpdateNextTimeToFire();
    }

    protected override Vector3 Target()
    {
        return OwnerSniper.aimPos;
    }
}
