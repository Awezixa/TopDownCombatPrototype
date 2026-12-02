using UnityEngine;

// Applies timed status effects (burn, blind) 
public class StatusEffectHandler : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sprite;

    [Header("Visuals")]
    [SerializeField] private Sprite burnIcon;    
    [SerializeField] private Sprite blindIcon;   
    [SerializeField] private Vector3 iconOffset = new Vector3(0f, 1.5f, 0f);
    [SerializeField] private float iconSize = 0.5f;      // world units
    [SerializeField] private float iconSpacing = 0.55f;
    [SerializeField] private Color burnColor = new Color(1f, 0.45f, 0.1f);
    [SerializeField] private Color blindColor = new Color(0.35f, 0.35f, 0.55f);

    //burn components
    private const float TickInterval = 0.5f;
    private Health health;
    private float burnTimer, burnDps, burnTick;
    private ElementType burnType = ElementType.None;

    //blind components
    private float blindTimer;
    private SpriteRenderer burnIconRenderer, blindIconRenderer;

    public bool IsBlinded => blindTimer > 0f;
    public bool IsBurning => burnTimer > 0f;

    private void Awake()
    {
        health = GetComponent<Health>();
        if (sprite == null) sprite = GetComponentInChildren<SpriteRenderer>();
        burnIconRenderer = MakeIcon(burnIcon, "BurnIcon");
        blindIconRenderer = MakeIcon(blindIcon, "BlindIcon");
    }

    private SpriteRenderer MakeIcon(Sprite s, string objectName)
    {
        if (s == null) return null;
        GameObject go = new GameObject(objectName);
        SpriteRenderer r = go.AddComponent<SpriteRenderer>();//gets sprite renderer and adds it to character
        r.sprite = s;
        r.sortingOrder = 40;
        go.transform.localScale = Vector3.one * (iconSize / s.bounds.size.x);
        go.SetActive(false);
        return r;
    }

    private void OnDestroy()
    {
        if (burnIconRenderer != null) Destroy(burnIconRenderer.gameObject);
        if (blindIconRenderer != null) Destroy(blindIconRenderer.gameObject);
    }

    // element is optional, so existing calls with three arguments still compile
    public void Apply(StatusEffects type, float duration, float strength, ElementType element = ElementType.None)
    {
        switch (type)
        {
            case StatusEffects.Burn:
                if (burnTimer <= 0f) burnTick = TickInterval;
                burnTimer = duration;
                burnDps = strength;
                burnType = element;
                break;
            case StatusEffects.Blind:
                blindTimer = duration;
                break;
        }
    }

    private void Update()
    {
        if (burnTimer > 0f)
        {
            burnTimer -= Time.deltaTime;
            burnTick -= Time.deltaTime;
            if (burnTick <= 0f)
            {
                burnTick += TickInterval;
                health.TakeTypedDamage(burnDps * TickInterval, burnType);
            }
        }
        if (blindTimer > 0f) blindTimer -= Time.deltaTime;

        UpdateTint();
    }

    private void UpdateTint()
    {
        if (sprite == null) return;

        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 10f);
        Color c = Color.white;

        if (IsBurning && IsBlinded) c = Color.Lerp(burnColor, blindColor, pulse);   // alternates between both
        else if (IsBurning) c = Color.Lerp(Color.white, burnColor, 0.5f + 0.5f * pulse);
        else if (IsBlinded) c = blindColor;

        sprite.color = c;
    }

    private void LateUpdate()
    {
        // line the active icons up in a row above the enemy
        bool burn = IsBurning && burnIconRenderer != null;
        bool blind = IsBlinded && blindIconRenderer != null;
        int count = (burn ? 1 : 0) + (blind ? 1 : 0);

        if (burnIconRenderer != null) burnIconRenderer.gameObject.SetActive(burn);
        if (blindIconRenderer != null) blindIconRenderer.gameObject.SetActive(blind);
        if (count == 0) return;

        float x = -(count - 1) * 0.5f * iconSpacing;
        Vector3 basePos = transform.position + iconOffset;

        if (burn) { burnIconRenderer.transform.position = basePos + new Vector3(x, 0f, 0f); x += iconSpacing; }
        if (blind) { blindIconRenderer.transform.position = basePos + new Vector3(x, 0f, 0f); }
    }
}