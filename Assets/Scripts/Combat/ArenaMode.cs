using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// Wave mode: press Enter to start, survive 3 waves of random enemies. Break restores player health only.
public class WaveManager : MonoBehaviour
{
    private enum GameState { WaitingToStart, InWave, Won, Lost }

    //needed things for game to work
    [SerializeField] private Health playerHealth;
    [SerializeField] private EnemySpawner testSpawner;
    [SerializeField] private GameObject soldierPrefab;
    [SerializeField] private GameObject warlockPrefab;
    [SerializeField] private GameObject shieldPrefab;
    [SerializeField] private TMP_Text bannerText;
    [SerializeField] private TMP_Text infoText;

    //wave things
    [SerializeField] private int totalWaves = 3;
    [SerializeField] private int minEnemies = 5;
    [SerializeField] private int maxEnemies = 7;
    [SerializeField] private float breakTime = 10f;
    [SerializeField] private float spawnDelay = 0.3f;

    //spawn area 
    [SerializeField] private Vector2 areaCenter = Vector2.zero;
    [SerializeField] private Vector2 areaSize = new Vector2(20f, 10f);
    [SerializeField] private float minDistanceFromPlayer = 4f;
    [SerializeField] private float spawnClearRadius = 0.6f;
    [SerializeField] private LayerMask blockedLayers;

    //spawn areas
    private GameState state = GameState.WaitingToStart;
    private int currentWave;
    private int remaining;

    private void Awake() => Time.timeScale = 1f;

    private void Start()
    {
        bannerText.text = "PRESS ENTER TO START";
        infoText.text = "Test mode: 1/2/3 spawn enemies";
    }

    private void OnDestroy()
    {
        if (playerHealth != null) playerHealth.Died -= OnPlayerDied;
    }

    private void Update()
    {
        bool enter = Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);

        switch (state)
        {
            //different game states to know when to start game
            case GameState.WaitingToStart:
                if (enter) StartGame();
                break;

                //update text when in arena mode
            case GameState.InWave:
                infoText.text = $"Wave {currentWave}/{totalWaves}   Enemies left: {remaining}";
                break;

                //if win or lose just reload the scene
            case GameState.Won:
            case GameState.Lost:
                if (enter) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                break;
        }
    }

    private void StartGame()
    {
        foreach (EnemyBase e in FindObjectsByType<EnemyBase>(FindObjectsSortMode.None))
            Destroy(e.gameObject);
        if (testSpawner != null) testSpawner.enabled = false;

        playerHealth.Died += OnPlayerDied;
        StartCoroutine(GameLoop());
    }

    private IEnumerator GameLoop()
    {
        for (int i = 1; i <= totalWaves; i++)
        {
            currentWave = i;
            state = GameState.InWave;

            bannerText.text = $"WAVE {i}";
            yield return new WaitForSeconds(1.5f);
            bannerText.text = "";

            // random size each wave (max is exclusive for ints, so +1)
            int count = Random.Range(minEnemies, maxEnemies + 1);
            remaining = count;

            for (int n = 0; n < count; n++)
            {
                SpawnEnemy(RandomPrefab());
                yield return new WaitForSeconds(spawnDelay);
            }

            while (remaining > 0) yield return null;

            if (i == totalWaves) break;

            playerHealth.RestoreFull();
            infoText.text = "";
            for (float t = breakTime; t > 0f; t -= Time.deltaTime)
            {
                bannerText.text = $"WAVE {i} CLEARED\nNext wave in {Mathf.CeilToInt(t)}";
                yield return null;
            }
        }

        state = GameState.Won;
        bannerText.text = "YOU SURVIVED!\nPress Enter to play again";
        infoText.text = "";
        Time.timeScale = 0f;
    }

    //roll and spawn a random enemy prefab
    private GameObject RandomPrefab()
    {
        int roll = Random.Range(0, 3);
        return roll == 0 ? soldierPrefab : roll == 1 ? warlockPrefab : shieldPrefab;
    }

    //spawning the enemy into one of the slots available
    private void SpawnEnemy(GameObject prefab)
    {
        GameObject go = Instantiate(prefab, FindSpawnPoint(), Quaternion.identity);
        Health h = go.GetComponent<Health>();
        if (h != null) h.Died += OnEnemyDied;
        else remaining--;
    }

    //
    private void OnEnemyDied() => remaining = Mathf.Max(0, remaining - 1);

    //
    private void OnPlayerDied()
    {
        if (state == GameState.Won || state == GameState.Lost) return;
        StopAllCoroutines();
        state = GameState.Lost;
        bannerText.text = "GAME OVER\nPress Enter to try again";
        infoText.text = "";
        Time.timeScale = 0f;
    }

    private Vector2 FindSpawnPoint()
    {
        Vector2 candidate = areaCenter;
        for (int i = 0; i < 30; i++)
        {
            candidate = areaCenter + new Vector2(
                Random.Range(-areaSize.x * 0.5f, areaSize.x * 0.5f),
                Random.Range(-areaSize.y * 0.5f, areaSize.y * 0.5f));

            bool farFromPlayer = Vector2.Distance(candidate, playerHealth.transform.position) >= minDistanceFromPlayer;
            bool free = Physics2D.OverlapCircle(candidate, spawnClearRadius, blockedLayers) == null;
            if (farFromPlayer && free) return candidate;
        }
        return candidate;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(areaCenter, areaSize);
    }
}