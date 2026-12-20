using System;
using Unity.Mathematics;
using UnityEngine;

/// <summary>
/// Mannequin Cultist(?), a tortured soul given new meaning in life by fitting in with the people.
/// The "people" in question being mannequins. Will not attack the player on sight unless given the chance.
/// </summary>
[RequireComponent(typeof(MannequinPoses))]
public class MannequinEnemy : Enemy, IHasMeleeAttack
{
    public enum Goal
    {
        Default = 0,
        GetWeapon = 1
    }

    [Header("Mannequin Enemy Properties")]
    // This enemy is still/static/fixed by default even when they spot the player, when they *actually* start chasing the player, this value will set the movement speed.
    public float combatMovementSpeed = 2f;

    [Tooltip("How close (preferrably within detection range, outside attack range) the player needs to be for this enemy to start moving to the player")]
    public float defaultEngageRange = 1f;
    [Tooltip("Whether or not the enemy will start chasing the player when they're within engagement range")]
    public bool canEngage = true;

    public Transform Hand;
    public Rigidbody handRB;

    [Header("Dynamic")]
    public Goal goal = Goal.Default;
    [SerializeField] private float engageRange;
    [field:SerializeField] public bool PlayerInTrigger { get; set; } = false;

    [field:SerializeField] public bool isEngaging { get; private set; } = false;
    // Something to discuss maybe: Double range when the player isn't looking at the mannequin, making them "active" at a further distance when the player is facing away

    [SerializeField] private bool bPlayerSaw = false;
    [SerializeField] private float PlayerSawTime = 0f;
    [field: SerializeField] public LookScript lookComponent { get; private set; }

    private float difficultyFOVScale { get { return ( Math.Clamp(160f - Player.playerCinemachineCamera.Lens.FieldOfView, 90, 160) + (10f * (4 - PlayerPrefs.GetInt("DIFFICULTY")))); } }
    private float distToPlayer
    {
        get { return (this.gameObject.transform.position - Player.gameObject.transform.position).sqrMagnitude; }
    }

    public bool moveWhileAttacking { get; set; } = true;

    private float lastTwitchTime;

    [field: SerializeField] public Enemy_Weapon_Base nearWeapon { get; private set; }

    [SerializeField] protected Enemy_Weapon_Base currentWeapon;

    private float currDeathTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CreateStateMachine(new StateMachine_Mannequin(this));
        engageRange = defaultEngageRange;
        moveWhileAttacking = goal == Goal.GetWeapon ? false : moveWhileAttacking;
        if (SpawnAgro)
        {
            EngagePlayer();
        }
    }

    void Awake()
    {
        if (lookComponent == null)
            lookComponent = gameObject.GetComponent<LookScript>();
        base.Startup();
    }

    void OnValidate()
    {
        engageRange = defaultEngageRange;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = ColorsExt.orange;
        Gizmos.DrawWireSphere(transform.position, engageRange);
    }

    // Update is called once per frame
    void Update()
    {
        if (stateMachine.CurrentState is ChaseState && !isEngaging)
        {
            if (!isEngaging)
            {
                Vector3 Dir = (Player.playerCinemachineCamera.gameObject.transform.position - lookComponent.headBone.position).normalized;
                float Angle = Vector3.Angle(Dir, Player.playerCinemachineCamera.gameObject.transform.forward);
                //Debug.Log("(Angle: " + Angle + ")" + "(Required Angle to Pass: " + difficultyFOVScale + ")");
                if (lookComponent.lookEnabled && (Mathf.Abs(Angle)) > difficultyFOVScale)
                {
                    if (!bPlayerSaw)
                    {
                        bPlayerSaw = true;
                        PlayerSawTime = UnityEngine.Random.Range(0.05f, 0.25f);
                    }
                    if (PlayerSawTime <= 0)
                    {
                        //Debug.Log("I am no longer looking");
                        lookComponent.SetLookSpeed(lookComponent.defaultLookSpeed * 2f);
                        lookComponent.DisableLooking();
                    }
                    else if (bPlayerSaw && PlayerSawTime > 0)
                    {
                        PlayerSawTime -= Time.deltaTime;
                    }
                }
                else if (!lookComponent.lookEnabled)
                {
                    //Debug.Log("I should be looking. (Angle: "+Angle+")");
                    if (Mathf.Abs(Angle) < difficultyFOVScale) // These two if statements should switch if you're debugging the angle
                    {
                        bPlayerSaw = false;
                        SpottedPlayer();
                        lookComponent.EnableLooking();
                    }
                }
                if (distToPlayer < math.square(engageRange)) // This is squared distance check
                    EngagePlayer();
            }
        }

        base.BaseUpdate();
    }

    public Transform FindNearestWeapon()
    {
        Enemy_Weapon_Base[] availableWeapons = FindObjectsByType<Enemy_Weapon_Base>(FindObjectsSortMode.None);

        if (availableWeapons.Length >= 1)
            nearWeapon = availableWeapons[0];

        foreach (Enemy_Weapon_Base weapon in availableWeapons) {
            if (weapon.type == IEnemyWeapon.WeaponType.Ranged) continue;
            if ((this.gameObject.transform.position - weapon.gameObject.transform.position).magnitude < (this.gameObject.transform.position - nearWeapon.gameObject.transform.position).magnitude)
                nearWeapon = weapon;
        }

        return nearWeapon.transform;
    }

    public void SetDesirableWeapon(Transform weapon)
    {
        if (weapon)
            nearWeapon = weapon.gameObject.GetComponent<Enemy_Weapon_Base>();
    }

    public void GrabWeapon(Enemy_Weapon_Base weapon)
    {
        lookComponent.ResetHead();
        lookComponent.DisableLooking();

        if (Hand)
        {
            //weapon.transform.SetParent(Hand, true);
            weapon.transform.parent = Hand;
            weapon.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        }

        currentWeapon = weapon;
        currentWeapon.Grabbed(this);

        // Load Weapon stats
        damage = currentWeapon.weaponDamage;
        switch (currentWeapon.type)
        {
            default:
                attackRange = currentWeapon.meleeRange;
                break;
        }

        //TODO: Anims?

        if (goal == Goal.GetWeapon)
            goal = Goal.Default;

        moveWhileAttacking = true;
    }

    void FixedUpdate()
    {
        if (isEngaging)
        {
            if (Time.time > lastTwitchTime)
            {
                lastTwitchTime = Time.time + UnityEngine.Random.Range(2f, 8f);
                if (UnityEngine.Random.Range(0f, 1f) > 0.5f)
                {
                    animator.SetTrigger("Twitch");
                }
            }
            if (goal == Goal.GetWeapon)
            {
                lookComponent.SetFocusPoint(Player.playerCinemachineCamera.gameObject.transform);
                lookComponent.EnableLooking();
            }
        }

        if (Health < 0 && currentWeapon)
        {
            if (Time.time > currDeathTime)
            {
                DropWeapon();
            }
        }
    }

    public override bool SpottedPlayer()
    {
        lookComponent.ResetLookSpeed();
        lookComponent.SetFocusPoint(Player.playerCinemachineCamera.gameObject.transform);
        return false;
    }

    public void EngagePlayer()
    {
        isEngaging = true;
        AlwaysChase = true; // Do not go back to idle: when the player is outside the range, we want them persistent like the melee cultists when they're active.
        lookComponent.ResetHead();
        animator.SetTrigger("StartMoving");
        movementSpeed = combatMovementSpeed;
        agent.speed = movementSpeed;
        agent.angularSpeed = 7200f;
        agent.acceleration = 80f;
        if (stateMachine.CurrentState is not ChaseState)
        {
            stateMachine.Initialize(stateMachine._chaseState);
        }
    }

    public override void TakeDamage(float amount)
    {
        if (!isEngaging)
        {
            stateMachine.TransitionTo(stateMachine._chaseState);
            EngagePlayer();
        }
        base.TakeDamage(amount);
    }

    public void SetPlayerInTrigger(bool boolean)
    {
        PlayerInTrigger = boolean;
    }

    public override void TakeDamage(float amount, ShellBase.ShellType type)
    {
        if (Health < 0) return;

        TakeDamage(amount);

        if (Health < 0)
            currDeathTime = Time.time + 0.1f;
    }

    protected void DropWeapon()
    {
        if (currentWeapon)
        {
            if (handRB)
                currentWeapon.Drop(handRB.linearVelocity, handRB.angularVelocity);
            else
                currentWeapon.Drop();
        }
    }
}
