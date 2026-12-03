using UnityEngine;

public class SoldierEnemy : EnemyBase
{
    private enum State { Idle, Chase, Telegraph, Slash, Recover }

    [SerializeField] private LineRenderer telegraphLine;
    [SerializeField] private State state;                  
    [SerializeField] private float sightRadius = 6f;       
    [SerializeField] private float slashAngle = 180f;      // 180 = semi-circle
    [SerializeField] private int arcSegments = 16;         
    [SerializeField] private float slashFlashTime = 0.15f; // how long the arc stays visible after the hit
    
    //sword details for animations
    [SerializeField] private Transform swordPivot;
    [SerializeField] private float swordIdleAngle = -60f;   

    private Vector2 slashDir;
    private float stateStart;

    private float TimeInState => Time.time - stateStart;
    private void SetState(State s) { state = s; stateStart = Time.time; }

    protected override void Start()
    {
        base.Start();
        if (telegraphLine != null) telegraphLine.enabled = false;
    }

    private void Update()
    {
        if (player == null) return;

        //to walk to player or find player
        Vector2 toPlayer = player.position - transform.position;
        float dist = toPlayer.magnitude;

        if (state == State.Idle || state == State.Chase)
        {
            Vector2 look = (Vector2)player.position - (Vector2)transform.position;
            SetSword(look, swordIdleAngle);
        }



        switch (state)
        {
            case State.Idle:
                if (!status.IsBlinded && dist <= sightRadius) SetState(State.Chase);//if player isnt blinded then can go find and chase player
                break;

            case State.Chase:
                if (status.IsBlinded || dist > sightRadius) { SetState(State.Idle); break; }//to change and chase player if in sight

                //start of attack telegraph when player in range
                if (dist <= data.attackRange * 0.85f)
                {
                    slashDir = toPlayer.normalized;
                    SetSword(slashDir, -slashAngle * 0.5f);   // wind-up: sword raised at the start of the arc
                    ShowTelegraph(true, Color.red);
                    SetState(State.Telegraph);
                }
                else
                {
                    transform.position = Vector2.MoveTowards(transform.position, player.position, data.moveSpeed * Time.deltaTime);//if not attacking and in vision range go chase player
                }
                break;

            case State.Telegraph:
                if (TimeInState >= data.telegraphTime) Slash();
                break;

            case State.Recover:
                //downtime between slashes
                if (telegraphLine != null && telegraphLine.enabled && TimeInState >= slashFlashTime)
                    ShowTelegraph(false, Color.red);
                if (TimeInState >= data.attackCD) SetState(State.Idle);
                break;
        }
    }

    private void Slash()
    {
        // hit only if the player is inside the semi-circle
        Vector2 toPlayer = player.position - transform.position;
        bool inRange = toPlayer.magnitude <= data.attackRange;
        bool inArc = Vector2.Angle(slashDir, toPlayer) <= slashAngle * 0.5f;

        if (inRange && inArc) HitTarget(player.gameObject);   // no status: leave Status On Hit as None in the asset

        StartCoroutine(SwingSword(slashDir, slashFlashTime));
        audioManager?.PlaySFX(audioManager.slashAttack);
        ShowTelegraph(true, Color.darkRed);   // white flash = the slash 
        SetState(State.Recover);
    }

    //draws the semicircle from soldiers position
    private void ShowTelegraph(bool show, Color color)
    {
        if (telegraphLine == null) return;
        telegraphLine.enabled = show;
        if (!show) return;

        telegraphLine.startColor = color;
        telegraphLine.endColor = color;

        Vector3 origin = transform.position;
        float baseAngle = Mathf.Atan2(slashDir.y, slashDir.x) * Mathf.Rad2Deg;
        float startAngle = baseAngle - slashAngle * 0.5f;

        telegraphLine.positionCount = arcSegments + 3;
        telegraphLine.SetPosition(0, origin);
        for (int i = 0; i <= arcSegments; i++)
        {
            float a = (startAngle + slashAngle * i / arcSegments) * Mathf.Deg2Rad;
            Vector3 p = origin + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * data.attackRange;
            telegraphLine.SetPosition(i + 1, p);
        }
        telegraphLine.SetPosition(arcSegments + 2, origin);
    }

    // points the sword at an angle relative to direction
    private void SetSword(Vector2 dir, float offsetAngle)
    {
        if (swordPivot == null) return;
        float baseAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        swordPivot.rotation = Quaternion.Euler(0f, 0f, baseAngle + offsetAngle);
    }

    // sweeps the sword across the semi-circle attack
    private System.Collections.IEnumerator SwingSword(Vector2 dir, float duration)
    {
        float half = slashAngle * 0.5f;
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            float angle = Mathf.Lerp(-half, half, t / duration);
            SetSword(dir, angle);
            yield return null;
        }
        SetSword(dir, half);
    }






    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;   // sight radius
        Gizmos.DrawWireSphere(transform.position, sightRadius);
        if (data != null)
        {
            Gizmos.color = Color.red;  // slash radius
            Gizmos.DrawWireSphere(transform.position, data.attackRange);
        }
    }
}