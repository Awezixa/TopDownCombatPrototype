using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Health))]
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private float maxHP = 100f;

    private void Awake()
    {
        Health h = GetComponent<Health>();
        h.Init(maxHP);
        h.Died += OnDied;
    }

    private void OnDied()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}