using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.AI;


public class RoundManager : MonoBehaviour
{

    private void SpawnEnemyAt(Transform spawnPoint)
    {
        Vector3 spawnPos = spawnPoint.position;

        // Opcional: pequeño offset aleatorio para que no se apilen
        float randomRadius = 1.0f;
        Vector2 offset2D = Random.insideUnitCircle * randomRadius;
        spawnPos += new Vector3(offset2D.x, 0f, offset2D.y);

        NavMeshHit hit;
        // Buscamos un punto cercano en el NavMesh a 2 metros a la redonda
        if (NavMesh.SamplePosition(spawnPos, out hit, 2f, NavMesh.AllAreas))
        {
            Instantiate(enemyPrefab, hit.position, Quaternion.identity);
        }
        else
        {
            Debug.LogWarning("No se encontró NavMesh cerca de " + spawnPoint.name);
        }
    }

    public static RoundManager Instance { get; private set; }

    [Header("Enemigos")]
    [SerializeField] private GameObject enemyPrefab;      // Prefab del Enemy
    [SerializeField] private Transform[] spawnPoints;     // Puntos de spawn

    [Header("Rondas")]
    [SerializeField] private int maxRounds = 3;
    [SerializeField] private int enemiesFirstRound = 3;
    [SerializeField] private int enemiesPerRoundIncrease = 2;
    [SerializeField] private float timeBetweenRounds = 5f;

    private int currentRound = 0;
    private int enemiesAlive = 0;
    private bool gameWon = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        Debug.Log("RoundManager: iniciando ronda 1");
        StartNextRound();
    }

    private void StartNextRound()
    {
        if (gameWon)
        {
            Debug.Log("RoundManager: ya se ganó la partida, no se inician más rondas");
            return;
        }

        if (currentRound >= maxRounds)
        {
            Debug.Log("RoundManager: se alcanzó maxRounds, llamando a WinGame()");
            WinGame();
            return;
        }

        currentRound++;

        int enemiesThisRound = enemiesFirstRound + enemiesPerRoundIncrease * (currentRound - 1);
        enemiesAlive = enemiesThisRound;

        Debug.Log($"RONDA {currentRound} - Spawneando {enemiesThisRound} enemigos");

        SpawnEnemies(enemiesThisRound);
    }

    private void SpawnEnemies(int count)
    {
        if (enemyPrefab == null || spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("RoundManager: faltan enemyPrefab o spawnPoints. No se pueden spawnear enemigos.");
            return;
        }

        for (int i = 0; i < count; i++)
        {
            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
            Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);
        }
    }

    public void EnemyDied()
    {
        if (gameWon) return;

        enemiesAlive--;

        Debug.Log($"RoundManager: EnemyDied() llamado. Enemigos vivos restantes: {enemiesAlive}");

        if (enemiesAlive <= 0)
        {
            Debug.Log($"RONDA {currentRound} COMPLETADA. Iniciando próxima ronda en {timeBetweenRounds} segundos...");
            StartCoroutine(StartNextRoundWithDelay());
        }
    }

    private IEnumerator StartNextRoundWithDelay()
    {
        yield return new WaitForSeconds(timeBetweenRounds);
        StartNextRound();
    }

    private void WinGame()
    {
        gameWon = true;
        Debug.Log("¡GANASTE! Todas las rondas completadas.");

        SceneManager.LoadScene("WinScreen");
    }
}



