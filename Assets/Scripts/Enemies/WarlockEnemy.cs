using UnityEngine;

public class WarlockEnemy : EnemyBase
{
    private enum State { Idle, Telegraph, Recover }

    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private Color projectileColor = Color.red;
    [SerializeField] private LineRenderer telegraphLine;
    [SerializeField] private State state;

    [SerializeField] private int burstCount = 3;
    [SerializeField] private float burstDelay = 0.15f;
    [SerializeField] private float spreadAngle = 0f;

    private Vector2 lockedTarget;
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

        switch (state)
        {
            case State.Idle:
                if (status.IsBlinded) break;  
                float dist = Vector2.Distance(transform.position, player.position);
                //finding player position and locking it in to shoot at the player
                if (dist <= data.attackRange)
                {
                    lockedTarget = player.position;
                    ShowTelegraph(true);
                    SetState(State.Telegraph);
                }
                break;

            case State.Telegraph:
                if (TimeInState >= data.telegraphTime)
                {
                    Shoot();
                    //audioManager.PlaySFX(audioManager.projectile);
                    ShowTelegraph(false);
                    SetState(State.Recover);
                }
                break;
            //time between shots at the player
            case State.Recover:
                if (TimeInState >= data.attackCD) SetState(State.Idle);
                break;
        }
    }

    private void Shoot()
    {
        StartCoroutine(FireBurst());
    }

    private System.Collections.IEnumerator FireBurst()
    {
        for (int i = 0; i < burstCount; i++)
        {
            Vector2 origin = transform.position;
            Vector2 direction = status.IsBlinded ? Random.insideUnitCircle.normalized : lockedTarget - origin;//fires bullet randomly if enemy is blinded

            // fires the bullets in spread if angle added
            if (spreadAngle > 0f && burstCount > 1)
            {
                float offset = Mathf.Lerp(-spreadAngle, spreadAngle, i / (float)(burstCount - 1));
                direction = Quaternion.Euler(0f, 0f, offset) * direction;
            }

            //instantiation of the projectile
            Projectile p = Instantiate(projectilePrefab, origin, Quaternion.identity);
            audioManager?.PlaySFX(audioManager.projectile);
            audioManager.PlaySFX(audioManager.projectile);
            SpriteRenderer sr = p.GetComponentInChildren<SpriteRenderer>();
            if (sr != null) sr.color = projectileColor;

            //p.Configure(data.attackDmg, data.statusOnHit, data.statusDuration, data.statusStrength);
            p.SetOwner(transform);
            p.fireProj(direction);

            yield return new WaitForSeconds(burstDelay);
        }
    }


    private void ShowTelegraph(bool show)
    {
        if (telegraphLine == null) return;
        telegraphLine.enabled = show;
        if (!show) return;

        Vector3 origin = transform.position;
        Vector3 dir = ((Vector3)lockedTarget - origin).normalized;
        telegraphLine.positionCount = 2;
        telegraphLine.SetPosition(0, origin);
        telegraphLine.SetPosition(1, origin + dir * data.attackRange);
    }

    private void OnDrawGizmosSelected()
    {
        if (data == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, data.attackRange);
    }
}