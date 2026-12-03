using UnityEngine;

public class ProjectileAttack : MonoBehaviour, ICooldown
{
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float cooldown = 1f;
    [SerializeField] private Color projectileColor = new Color(0.6f, 0.2f, 0.9f);
    [SerializeField] private ElementType attackType;
    [SerializeField] private float blindDuration = 2f;

    private float nextFireTime;
    public bool IsReady => Time.time >= nextFireTime;
    public float CooldownNormalized => Mathf.Clamp01((nextFireTime - Time.time) / cooldown);
    public float RemainingTime => Mathf.Max(0f, nextFireTime - Time.time);

    AudioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }




    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q) && IsReady)
        {
            shoot();
            audioManager.PlaySFX(audioManager.projectile);
        }
    }

    private void shoot()
    {
        Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 origin = firePoint.position;
        Vector2 direction = mouseWorld - origin;

        Projectile p = Instantiate(projectilePrefab, origin, Quaternion.identity);
        SpriteRenderer sr = p.GetComponentInChildren<SpriteRenderer>();
        p.SetType(attackType);
        if (sr != null) sr.color = projectileColor;
        p.SetStatus(StatusEffects.Blind, blindDuration, 1f);//apply blinding status effect
        p.SetOwner(transform);
        p.fireProj(direction);

        nextFireTime = Time.time + cooldown;
    }





}
