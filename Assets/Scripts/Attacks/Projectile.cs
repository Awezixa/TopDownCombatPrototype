using UnityEngine;

// Generic projectile
public class Projectile : MonoBehaviour
{
    [SerializeField] private float projSpeed = 8f;
    [SerializeField] private float Damage = 10f;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private LayerMask hitLayers;   // targets + walls

    private StatusEffects statusType = StatusEffects.None;// if warlocks to apply or player
    private ElementType attackType = ElementType.None;
    private float statusDuration, statusStrength;
    private Rigidbody2D rb;
    private Transform owner;


    public void SetType(ElementType t) => attackType = t;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    //allows the projectile to apply a status effect
    public void Configure(float dmg, StatusEffects type, float duration, float strength)
    {
        Damage = dmg;
        statusType = type;
        statusDuration = duration;
        statusStrength = strength;
    }

    // who fired this, so it can never hit them
    public void SetOwner(Transform shooter) => owner = shooter;

    public void fireProj(Vector2 Dir)
    {
        Dir.Normalize();
        transform.right = Dir;
        rb.linearVelocity = Dir * projSpeed;
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        // never hit the shooter 
        if (owner != null && collision.transform.IsChildOf(owner)) return;

        // ignore anything not on hitLayers 
        if ((hitLayers.value & (1 << collision.gameObject.layer)) == 0) return;

        Health h = collision.GetComponentInParent<Health>();
        bool damaged = h != null && h.TakeDamage(Damage, transform.position, attackType);//adapt projectile damage to type its given

        // a blocked shot applies no status either
        if (damaged && statusType != StatusEffects.None)
            collision.GetComponentInParent<StatusEffectHandler>()?.Apply(statusType, statusDuration, statusStrength);

        Destroy(gameObject);
    }
}