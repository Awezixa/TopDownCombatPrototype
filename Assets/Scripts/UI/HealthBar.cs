using UnityEngine;
using UnityEngine.UI;


public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image fill;            // Image Type = Filled, Horizontal
    [SerializeField] private Health target;         // set in the Inspector for the HUD bar
    [SerializeField] private bool followTarget;     // true for floating bars
    [SerializeField] private Vector3 offset = new Vector3(0f, 1f, 0f);

    // called by HealthBarSpawner for floating bars
    public void Attach(Health health, Vector3 worldOffset, Color color)
    {
        target = health;
        followTarget = true;
        offset = worldOffset;
        fill.color = color;
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            if (followTarget) Destroy(gameObject);   // target died or was destroyed
            return;
        }

        fill.fillAmount = target.execute;
        if (followTarget) transform.position = target.transform.position + offset;
    }
}