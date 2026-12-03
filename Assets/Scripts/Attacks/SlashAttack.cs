using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlashAttack : MonoBehaviour, ICooldown
{
    [SerializeField] private Transform swordPivot;
    [SerializeField] private GameObject swordVisual;

    [SerializeField] private float range = 1.8f;
    [SerializeField] private float arcAngle = 150f;
    [SerializeField] private float bladeWidth = 35f;
    [SerializeField] private float swingTime = 0.18f;
    [SerializeField] private float damage = 6f;
    [SerializeField] private float cooldown = 0.7f;
    [SerializeField] private LayerMask enemyLayers;
    [SerializeField] private ElementType attackType;
    private float nextUseTime;
    private bool swinging;

    public bool IsReady => Time.time >= nextUseTime && !swinging;
    public float CooldownNormalized => Mathf.Clamp01((nextUseTime - Time.time) / cooldown);
    public float RemainingTime => Mathf.Max(0f, nextUseTime - Time.time);

    AudioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }



    private void Start()
    {
        if (swordVisual != null) swordVisual.SetActive(false);
    }

    private void Update()
    {
        //right click is the slash attack (can rebind later when everything is complete)
        if (Input.GetMouseButtonDown(1) && IsReady)
        {
            nextUseTime = Time.time + cooldown;
            StartCoroutine(Swing());
            audioManager.PlaySFX(audioManager.slashAttack);
        }
    }

    private IEnumerator Swing()
    {
        swinging = true;
        if (swordVisual != null) swordVisual.SetActive(true);

        HashSet<Health> alreadyHit = new HashSet<Health>();   // one hit per enemy per swing
        float half = arcAngle * 0.5f;

        for (float t = 0f; t < swingTime; t += Time.deltaTime)
        {
            // sweep from one side of the aim direction to the other
            float angle = Mathf.Lerp(half, -half, t / swingTime);
            swordPivot.localRotation = Quaternion.Euler(0f, 0f, angle);

            HitEnemiesUnderBlade(alreadyHit);
            yield return null;
        }

        //deactivate the sword sprite after the swing attack
        swordPivot.localRotation = Quaternion.identity;
        if (swordVisual != null) swordVisual.SetActive(false);
        swinging = false;

    }

    private void HitEnemiesUnderBlade(HashSet<Health> alreadyHit)
    {
        Vector2 origin = transform.position;
        Vector2 bladeDir = swordPivot.right;

        //checks for each collider that the sword goes over and hits all it crosses
        foreach (Collider2D col in Physics2D.OverlapCircleAll(origin, range, enemyLayers))
        {
            Health h = col.GetComponentInParent<Health>();//finds the health property and assigns damage
            if (h == null || alreadyHit.Contains(h)) continue;


            Vector2 toTarget = (Vector2)col.transform.position - origin;
            if (Vector2.Angle(bladeDir, toTarget) > bladeWidth * 0.5f) continue;//checking if the blade hits the object or not

            alreadyHit.Add(h);
            h.TakeDamage(damage, origin, attackType);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}