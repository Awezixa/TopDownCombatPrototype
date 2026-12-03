using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Health))]
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private float maxHP = 100f;
    AudioManager audioManager;

    private void Awake()
    {
        Health h = GetComponent<Health>();
        h.Init(maxHP);
        h.Died += OnDied;
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    private void OnDied()
    {
        audioManager.PlaySFX(audioManager.death);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}