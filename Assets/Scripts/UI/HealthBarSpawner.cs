using UnityEngine;


[RequireComponent(typeof(Health))]
public class HealthBarSpawner : MonoBehaviour
{
    [SerializeField] private HealthBar barPrefab;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1f, 0f);
    [SerializeField] private Color fillColor = Color.red;

    private void Start()
    {
        HealthBar bar = Instantiate(barPrefab);
        bar.Attach(GetComponent<Health>(), offset, fillColor);
    }
}