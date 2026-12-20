using FMODUnity;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class Juggernaut : Enemy, IHasMeleeAttack, IHasRangedAttack
{
    public bool moveWhileAttacking { get; set; } = true;

    [Header("Juggernaut Variables")]

    [SerializeField] private float _shotOffset;
    public float shotOffset { get { return _shotOffset; } }
    public GameObject ProjectilePrefab;

    public bool PlayerInTrigger { get; set; }

    public bool useFirePoints { get; set; } = false;

    public List<Transform> FirePoints { get; set; }

    public float tooCloseRange { get; set; } = 0f;

    public float minFireRate { get; set; } = 0f;
    public float maxFireRate { get; set; } = 0f;

    public float maxDistanceFromPlayer { get; set; } = 0f;

    /// <summary>
    /// when chasing, the Juggernaut will attempt to get withing melee range withing a certain period of time (this.)
    /// If not, it will attempt a ranged attack. 
    /// </summary>
    public float TimeToRangedAttack = 5f;

    /// <summary>
    /// the next time the Juggernaut will be able to make a ranged attack
    /// </summary>
    public float nextTimeToRangedAttack { get; private set; }

    public bool hasLOS { get; }

    public float nextTimeToFire { get; set; }

    public EventReference meleeSwingSound;
    public EventReference rangeAttackSound;
    public EventReference fireBallSound;

    private void Awake()
    {
        CreateStateMachine(new StateMachine_Juggernaut(this));
        base.Startup();
    }

    /*private void Start()
    {
        //base.Startup();

        Health = maxHealth;
        agent.speed = movementSpeed;
        agent.acceleration = 10f;

        stateMachine = new StateMachine(this);
        stateMachine.Initialize(stateMachine._idleState);

        Player = FindFirstObjectByType<PlayerBehavior>();
        agent = GetComponent<NavMeshAgent>();

        // I guess, whatever
        if (soundEvents == null)
            soundEvents = this.gameObject.GetComponent<SimpleSoundEvent>();
        if (soundEvents == null)
            soundEvents = this.AddComponent<SimpleSoundEvent>();
        vocalCoolDown = defaultVocalCoolDown;

        if (gibSound.IsNull)
        {
            gibSound = RuntimeManager.PathToEventReference("event:/Explosions/Gib_Explosion");
        }
    }*/

    private void Update()
    {
        //base.BaseUpdate();

        stateMachine.Update();
        //Debug.Log(stateMachine.CurrentState);

        HandleAnimation();

        //Controls Idle/Walking/Running 
        //animator.SetFloat("Velocity X", agent.velocity.x);
        //animator.SetFloat("Velocity Y", agent.velocity.z);
    }


    public override void TakeDamage(float amount)
    {
        Health -= amount;

        animator.SetTrigger("Hit");
        Debug.Log("ouchie " + Health);

        if (Health <= 0 & Dead == false)
        {
            stateMachine.TransitionTo(stateMachine._deadState);
            agent.enabled = false;
            Dead = true;

            //Destroy(gameObject);
            //StartCoroutine(SpawnDeathBloodPool());
        }

        if (stateMachine.CurrentState == stateMachine._idleState)
        {
            //make agro if damaged from far away
            stateMachine.TransitionTo(stateMachine._chaseState);
        }
        else if (stateMachine.CurrentState == stateMachine._chaseState)
        {
            //pause enemy when damaging it
            stateMachine._cooldownState.SetCooldownTime(damageCooldown);
            stateMachine.TransitionTo(stateMachine._cooldownState);
        }

        if (TryGib())
            return;
    }

    public void SetNextRangedAttackTime()
    { 
        nextTimeToRangedAttack = Time.time + TimeToRangedAttack;
    }

    public override void Shoot()
    {
        //animate
        animator.SetTrigger("RangedAttacking");
        if (!IsOnVocalCooldown())
            PlayVoice(rangeAttackSound);
        vocalCoolDown = 1f;

        // Moved the projectile logic to it's own private method below to sync animation with code easier. Change it if you'd like :) - Tommy

        Invoke(nameof(ShootLogic), 1f);
    }

    private void ShootLogic()
    {
        // Prevent post-mortem Fireball
        if (Dead) return;

        //animator.SetBool("RangedAttacking", false);
        //get object from the pool (eventually)
        GameObject bullet = GameObject.Instantiate(ProjectilePrefab, this.transform.position + this.transform.forward, this.transform.rotation, this.transform);
        bullet.SetActive(true);
        //set transform to that of enemy's gun (seperated for pooling)
        //bullet.transform.position = hand position
        //bullet.transform.rotation = hand position
        //bullet.transform.parent = transform;


        Vector3 playerCurrPos = Player.transform.position + new Vector3(UnityEngine.Random.Range(-shotOffset, shotOffset),
            UnityEngine.Random.Range(-shotOffset, shotOffset), UnityEngine.Random.Range(-shotOffset, shotOffset));
        bullet.GetComponent<EnemyBullet>().GiveTarget(playerCurrPos);

        //play sound
        //RuntimeManager.PlayOneShot(firingSound, transform.position);
        soundEvents.PlaySoundAttached(fireBallSound);
    }

    //private void OnTriggerEnter(Collider other)
    //{
    //    if (other.tag == "Player") PlayerInTrigger = true;
    //}

    //private void OnTriggerExit(Collider other)
    //{
    //    if (other.tag == "Player") PlayerInTrigger = false;
    //}

    public void SetPlayerInTrigger(bool boolean)
    {
        PlayerInTrigger = boolean;
    }
}