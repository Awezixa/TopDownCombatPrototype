using UnityEngine;

// Base class for all enemies: loads stats from EnemyStats, sets up health and status effects.
[RequireComponent(typeof(Health), typeof(StatusEffectHandler))]
public abstract class EnemyBase : MonoBehaviour
{
    [SerializeField] protected EnemyStats data;

    protected Health health;
    protected StatusEffectHandler status;
    protected Transform player;


    protected AudioManager audioManager;

    protected virtual void Awake()
    {
        //set up and establish individual enemies health, effects and whether are dead or not
        //add weaknessess and types here as well
        health = GetComponent<Health>();
        status = GetComponent<StatusEffectHandler>();
        health.Init(data.maxHP);
        health.Type = data.type; //give enemies their type to help deal with damage calculations later
        health.Died += OnDied;

        GameObject a = GameObject.FindGameObjectWithTag("Audio");
        if (a != null) audioManager = a.GetComponent<AudioManager>();
    }

    protected virtual void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;
    }

    protected void HitTarget(GameObject target)
    {
        target.GetComponent<IDamageable>()?.TakeDamage(data.attackDmg);
        target.GetComponent<StatusEffectHandler>()?.Apply(data.statusOnHit, data.statusDuration, data.statusStrength);
    }


    protected virtual void OnDied()
    {
        audioManager?.PlaySFX(audioManager.death);
        Destroy(gameObject);
    }
}