using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ManagerSpawnEnemy : MonoBehaviour
{
    [SerializeField] private List<GameObject> enemies; // List of enemy prefabs
    [SerializeField] private float cooldown_spawn; // Time between spawn waves
    [SerializeField] private float timer_spawn; // Timer for next spawn
    [SerializeField] private GameObject bossSurgindo; // Reference to the "boss appearing" prefab
    public bool can_spawn_enemy = true; // Flag to allow/disallow enemy spawn
    public int enemies_vivos; // Current number of alive enemies
    private int quantidade_enemies; // Number of enemies to spawn
    private GameObject inimigo; // Temporary reference for instantiated enemy
    public GameObject level_text_gameobject; // UI element displaying the level
    private bool boss_spawned = false; // Flag to prevent spawning boss multiple times
    public static ManagerSpawnEnemy Instance { get; private set; } // Singleton instance

    private void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    void Update()
    {
        Cooldown();   // Handles enemy spawn cooldown
        SpawnBoss();  // Checks if the boss should spawn
    }

    void SpawnEnemies()
    {
        quantidade_enemies = ManagerLevel.Instance.Level * 4; // Number of enemies scales with level
        float CheckRadius = 0.5f; // Radius to avoid overlapping spawns
        int Attempts = 0; // Max attempts to place enemies

        if (enemies_vivos <= 0 && can_spawn_enemy) // Only spawn if no enemies are alive and spawning is allowed
        {
            while (quantidade_enemies > 0)
            {
                Attempts++;
                if (Attempts >= 200) break; // Prevent infinite loops

                int Chance = Random.Range(0, ManagerLevel.Instance.Level);
                int RandomPositionX = Random.Range(-8, 8);
                int RandomPositionY = Random.Range(6, 14);
                Vector2 SpawnPosition = new Vector2(RandomPositionX, RandomPositionY);

                // Choose enemy type based on chance
                if (Chance <= 3)
                {
                    inimigo = Instantiate(enemies[0], SpawnPosition, Quaternion.identity); // weaker enemy
                }
                else
                {
                    inimigo = Instantiate(enemies[1], SpawnPosition, Quaternion.identity); // stronger enemy
                }

                // Check for overlapping enemies
                Collider2D[] Colliders = Physics2D.OverlapCircleAll(SpawnPosition, CheckRadius);
                int EnemyCount = 0;
                foreach (var col in Colliders)
                {
                    if (col.gameObject.CompareTag("Enemy"))
                        EnemyCount++;
                }

                if (EnemyCount > 1) // If too close to another enemy, destroy the new one
                {
                    Destroy(inimigo);
                }
                else
                {
                    quantidade_enemies--; // Reduce enemies left to spawn
                    enemies_vivos++;      // Increment alive enemy count
                }
            }
        }
    }

    private void Cooldown()
    {
        if (enemies_vivos <= 0 && can_spawn_enemy)
        {
            if (timer_spawn < 0)
            {
                SpawnEnemies();      // Spawn new wave
                timer_spawn = cooldown_spawn; // Reset timer
            }
            else
            {
                timer_spawn -= Time.deltaTime;
            }
        }
    }

    void SpawnBoss()
    {
        // Spawn boss when level >= 10 and no enemies alive
        if (enemies_vivos <= 0 && ManagerLevel.Instance.Level >= 10 && !boss_spawned)
        {
            boss_spawned = true;
            StartCoroutine(SoundManager.Instance.music_fade_out()); // Fade out current music
            Invoke("TouchMusic", 4f); // Start boss music after 4 seconds
            Invoke("Instantiate", 5f); // Instantiate boss after 5 seconds
            can_spawn_enemy = false;
            level_text_gameobject.SetActive(false); // Hide level text
        }
    }

    void TouchMusic()
    {
        SoundManager.Instance.ambient_sound.clip = SoundManager.Instance.music_boss;
        SoundManager.Instance.ambient_sound.volume = 0f;
        SoundManager.Instance.PlayMusic(0f);
        StartCoroutine(SoundManager.Instance.music_fade_in()); // Fade in boss music
    }

    void Instantiate()
    {
        Instantiate(bossSurgindo); // Spawn the boss appearing animation/prefab
    }
}
