using UnityEngine;

public class GroundZone : MonoBehaviour
{
    private float lifetime;
    private float age;
    private SpriteRenderer sr;
    private Color baseColor;

    public static GroundZone Spawn(Vector2 position, float radius, float lifetime, Color color, Sprite circleSprite)
    {
        GameObject go = new GameObject("UltimateZone");
        go.transform.position = position;

        //draws the circle on the position where the bomb lands
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = circleSprite;
        renderer.color = color;
        renderer.sortingOrder = 1;

        // sprite diameter in world units is spriteSize
        float spriteDiameter = circleSprite.bounds.size.x;
        go.transform.localScale = Vector3.one * (radius * 2f / spriteDiameter);

        //creates the area and gives it the visible features
        GroundZone zone = go.AddComponent<GroundZone>();
        zone.lifetime = lifetime;
        zone.sr = renderer;
        zone.baseColor = color;
        return zone;
    }

    private void Update()
    {
        //to decay over time
        age += Time.deltaTime;
        Color c = baseColor;
        c.a = baseColor.a * (1f - age / lifetime);
        sr.color = c;
        if (age >= lifetime) Destroy(gameObject);
    }
}