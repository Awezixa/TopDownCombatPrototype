using UnityEngine;


public class ShieldEnemy : EnemyBase, IDamageBlocker
{
    private enum State { Idle, Telegraph, Charge, Recover }


    [SerializeField] private Transform shieldPivot;       // child that rotates to show where the shield faces
    [SerializeField] private LineRenderer telegraphLine;  // on its own child object
    [SerializeField] private State state;                 // visible in the Inspector for testing

    //vision cone for enemy
    [SerializeField] private float visionAngle = 90f;     // total cone width
    [SerializeField] private float turnSpeed = 120f;      // degrees per second


    [Range(0f, 360f)]
    [SerializeField] private float blockAngle = 120f;     // total width of the protected arc
    [SerializeField] private bool vulnerableWhileRecovering = false; //play into type and mechanic


    [SerializeField] private float chargeSpeed = 12f;
    [SerializeField] private float chargeDistance = 3.5f;
    [SerializeField] private float hitRadius = 0.8f;      // how close to the player counts as a hit
    [SerializeField] private float bodyRadius = 0.4f;     // used to stop at walls
    [SerializeField] private float recoverTime = 4f;      // stands still, can't turn
    [SerializeField] private LayerMask wallLayers;

    private float facingAngle;     // degrees, 0 = facing right
    private Vector2 chargeDir;
    private float travelled;
    private bool hitPlayer;
    private float stateStart;

    private float TimeInState => Time.time - stateStart;
    private void SetState(State s) { state = s; stateStart = Time.time; }
    private Vector2 Facing => new Vector2(Mathf.Cos(facingAngle * Mathf.Deg2Rad), Mathf.Sin(facingAngle * Mathf.Deg2Rad));

    protected override void Start()
    {
        base.Start();
        facingAngle = shieldPivot != null ? shieldPivot.eulerAngles.z : -90f;
        if (telegraphLine != null) telegraphLine.enabled = false;
    }

    //diff states for enemy
    private void Update()
    {
        if (player == null) return;

        switch (state)
        {
            case State.Idle:
                UpdateIdle();
                break;

            case State.Telegraph:
                if (TimeInState >= data.telegraphTime) StartCharge();
                break;

            case State.Charge:
                UpdateCharge();
                break;

            case State.Recover:   // no turning here
                if (TimeInState >= recoverTime) SetState(State.Idle);
                break;
        }
    }

    private void UpdateIdle()
    {
        if (status.IsBlinded) return;   // blinded can't see or track the player

        Vector2 toPlayer = player.position - transform.position;
        if (toPlayer.magnitude > data.attackRange) return;

        // 1.  player inside the cone direction is facing
        if (Vector2.Angle(Facing, toPlayer) <= visionAngle * 0.5f)
        {
            chargeDir = toPlayer.normalized;        // direction is locked so it can be dodged
            SetFacing(chargeDir);
            ShowTelegraph(true);
            SetState(State.Telegraph);
            return;
        }

        // 2. otherwise keep turning toward the player
        TurnToward(toPlayer, turnSpeed * Time.deltaTime);
    }

    //charging and attack
    private void StartCharge()
    {
        ShowTelegraph(false);
        travelled = 0f;
        hitPlayer = false;
        SetState(State.Charge);
    }

    private void UpdateCharge()
    {
        float step = chargeSpeed * Time.deltaTime;

        // stop at walls
        RaycastHit2D wall = Physics2D.CircleCast(transform.position, bodyRadius, chargeDir, step + 0.05f, wallLayers);
        if (wall.collider != null) { EndCharge(); return; }

        //transformation of charging towards player
        audioManager?.PlaySFX(audioManager.chargeAttack);
        transform.position += (Vector3)(chargeDir * step);
        travelled += step;

        if (!hitPlayer && Vector2.Distance(transform.position, player.position) <= hitRadius)
        {
            HitTarget(player.gameObject);
            hitPlayer = true;   
        }

        if (travelled >= chargeDistance) EndCharge();
    }

    private void EndCharge() => SetState(State.Recover);

    // facing and blocking 

    private void SetFacing(Vector2 dir)
    {
        facingAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        if (shieldPivot != null) shieldPivot.rotation = Quaternion.Euler(0f, 0f, facingAngle);
    }

    private void TurnToward(Vector2 dir, float maxDegrees)
    {
        float target = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        facingAngle = Mathf.MoveTowardsAngle(facingAngle, target, maxDegrees);
        if (shieldPivot != null) shieldPivot.rotation = Quaternion.Euler(0f, 0f, facingAngle);
    }

    // called by Health: true = this hit is blocked
    public bool Blocks(Vector2 sourcePosition)
    {
        if (vulnerableWhileRecovering && state == State.Recover) return false;
        Vector2 toSource = sourcePosition - (Vector2)transform.position;
        return Vector2.Angle(Facing, toSource) <= blockAngle * 0.5f;
    }

    // telegraph 

    private void ShowTelegraph(bool show)
    {
        if (telegraphLine == null) return;
        telegraphLine.enabled = show;
        if (!show) return;

        Vector3 origin = transform.position;
        telegraphLine.positionCount = 2;
        telegraphLine.SetPosition(0, origin);
        telegraphLine.SetPosition(1, origin + (Vector3)(chargeDir * chargeDistance));
    }


    //gizmos and visual stuff
    private void OnDrawGizmosSelected()
    {
        Vector2 fwd = shieldPivot != null ? (Vector2)shieldPivot.right : Vector2.down;

        if (data != null)
        {
            Gizmos.color = Color.yellow;   // vision cone and range
            Gizmos.DrawWireSphere(transform.position, data.attackRange);
            DrawArc(fwd, visionAngle, data.attackRange);
        }
        Gizmos.color = Color.cyan;         // protected arc
        DrawArc(fwd, blockAngle, 1.5f);
    }

    private void DrawArc(Vector2 forward, float angle, float length)
    {
        Vector3 a = Quaternion.Euler(0f, 0f, angle * 0.5f) * forward;
        Vector3 b = Quaternion.Euler(0f, 0f, -angle * 0.5f) * forward;
        Gizmos.DrawLine(transform.position, transform.position + a * length);
        Gizmos.DrawLine(transform.position, transform.position + b * length);
    }
}