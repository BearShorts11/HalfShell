using FMODUnity;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using static UnityEngine.UI.GridLayoutGroup;

public class RangedEnemy : Enemy, IHasRangedAttack
{
    [Header("Ranged Enemy Specific Variables")]
    public GameObject bulletPrefab;
    //private ObjectPool<GameObject> bulletPool; TODO
    /// <summary>
    /// If enemy is marked as free range (does  not use fire points), this is the distance at which the player is considered too close.
    /// AKA minimum distance between enemy and player
    /// </summary>
    [field:SerializeField] public float tooCloseRange { get; set; } = 10f;
    public float setFireRate = 2f;
    public float nextTimeToFire { get; set; } = 0;

    [field: SerializeField] public float minFireRate { get; set; } = 0.12f;
    [field:SerializeField] public float maxFireRate { get; set; } = 1.2f;

    private int clipSize = 9;
    private int currentClip;
    public float reloadTime = 2.35f;
    private bool bReloading = false;

    /// <summary>
    /// offsets the shot randomly between +/- shot offset on all axises
    /// </summary>
    [SerializeField] private float _shotOffset;
    public float shotOffset { get { return _shotOffset; } }

    public bool AllowSlugDrops = true;

    [Header("Fire Points Configuration")]
    [field: SerializeField] public bool useFirePoints { get; set; }
    [field: SerializeField] public List<Transform> FirePoints { get; set; }
    private Transform currentPoint;

    public Transform HeadPOV;

    public bool hasLOS
    {
        get {
            Physics.Linecast(HeadPOV.position, Player.transform.position, out RaycastHit hitinfo, 1 << 0 | 1 << 4 | 1 << 6 /*| 1 << 7*/ | 1 << 9 | 1 << 12);
            return hitinfo.collider.gameObject == Player.gameObject; }
    }

    [Header("Free Roam Configuration")]
    [field: SerializeField] public float maxDistanceFromPlayer { get; } = 25f;

    [Header("VFX/Sounds")]
    // Muzzleflash must be assigned in the Unity Editor as an existing game object in the enemy prefab -V
    public ParticleSystem muzzleflash;
    public EventReference firingSound;

    private void Awake()
    {
        CreateStateMachine(new StateMachine_RangedEnemy(this));
        base.Startup();
        currentClip = clipSize;
        if (HeadPOV == null)
        {
            HeadPOV = this.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        base.BaseUpdate();
    }

    public override void TakeDamage(float amount)
    {
        /*if (agent.velocity.x > 0 || agent.velocity.z > 0)
        {
            animator.Play("Pistol Hit Running");
        }
        else
        {
            animator.Play("Pistol Hit Reaction");
        }*/

        base.TakeDamage(amount);
    }

    private void Reload()
    {
        animator.Play("Reload");
        nextTimeToFire += reloadTime;
        Invoke(nameof(FinishReloading), reloadTime);
        bReloading = true;
    }

    private void FinishReloading()
    {
        currentClip = clipSize;
        nextTimeToFire += Random.Range(minFireRate, maxFireRate);
        bReloading = false;
    }

    public override void Shoot()
    {
        if (currentClip <= 0) 
        {
            if (bReloading) return;
            Reload();
            return; 
        }

        currentClip--;

        animator.Play("Pistol Shooting");

        //Transform gunChild =RecursiveFindChild(transform, "Pistol");

        //get object from the pool (eventually)
        GameObject bullet = GameObject.Instantiate(bulletPrefab);
        //set transform to that of enemy's gun (seperated for pooling)
        if (HeadPOV != null)
        {
            bullet.transform.SetPositionAndRotation(HeadPOV.position, HeadPOV.rotation);
        }
        else
        {
            bullet.transform.position = transform.position;
            bullet.transform.rotation = transform.rotation;
        }
        bullet.transform.parent = transform;

        // Distance modifier made as an attempt to make a fixed cone of inaccuracy as an attempt to make ranged enemies a better shot up close with high ShotOffset values
        float accuracyMod = shotOffset * (Vector3.Distance(this.gameObject.transform.position, Player.transform.position) / 15f);
        Vector3 accuracyOffset = new Vector3(
            UnityEngine.Random.Range(-accuracyMod, accuracyMod),
            UnityEngine.Random.Range(-accuracyMod, accuracyMod), 
            UnityEngine.Random.Range(-accuracyMod, accuracyMod)
            );
        Vector3 playerCurrPos = Player.transform.position + accuracyOffset;
        bullet.GetComponent<EnemyBullet>().GiveTarget(playerCurrPos);
        muzzleflash.Play(true);

        RuntimeManager.PlayOneShot(firingSound, transform.position);

        nextTimeToFire = Time.time + Random.Range(minFireRate, maxFireRate);
    }

}
