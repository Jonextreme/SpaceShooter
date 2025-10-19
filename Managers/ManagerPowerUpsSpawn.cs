using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ManagerPowerUpsSpawn : MonoBehaviour
{
    public static ManagerPowerUpsSpawn Instance { get; private set; } // Singleton instance

    [Tooltip("Chance of spawning power-ups in percentage (0 to 100)")]
    public float Chance; // Spawn chance in percentage

    [SerializeField] private List<GameObject> _powerUp; // List of power-up prefabs
    private GameObject _instantiatedPowerUp; // Reference to the last instantiated power-up

    private void Awake()
    {
        // Singleton pattern: ensures only one instance of ManagerPowerUpsSpawn exists
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    private void Update()
    {
        LimitedTimerPowerUps(); // Ensure timers do not exceed max limit
    }

    private void LimitedTimerPowerUps()
    {
        // Limit the duration of active power-ups to a maximum of 60 seconds
        if (ManagerPowerUp.Instance.Timer[1] >= 60f)
            ManagerPowerUp.Instance.Timer[1] = 60f;
        if (ManagerPowerUp.Instance.Timer[2] >= 60f)
            ManagerPowerUp.Instance.Timer[2] = 60f;
        if (ManagerPowerUp.Instance.Timer[3] >= 60f)
            ManagerPowerUp.Instance.Timer[3] = 60f;
        if (ManagerPowerUp.Instance.Timer[4] >= 60f)
            ManagerPowerUp.Instance.Timer[4] = 60f;
    }

    public void SpawnPowerUps(Vector3 position)
    {
        int randomPowerUp = Random.Range(0, 6); // Choose a random power-up index
        float randomNumber = Random.Range(0f, 1f); // Random value for chance check

        // Spawn power-up only if random number is less than chance percentage
        if (randomNumber < Chance / 100)
        {
            // Random direction for the spawned power-up to move
            float DirectionX = Random.Range(-1f, 1f);
            float DirectionY = Random.Range(-1f, 1f);

            // If the random power-up is "Life" and player already has 25+ HP, choose another power-up
            if (randomPowerUp == 5 && PlayerStatus.Instance.Hp >= 25)
            {
                randomPowerUp = Random.Range(0, 5); // Pick another power-up, excluding life
            }

            // Instantiate the power-up at the given position
            _instantiatedPowerUp = Instantiate(_powerUp[randomPowerUp], position, Quaternion.identity);

            // Give it an initial random velocity
            _instantiatedPowerUp.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(DirectionX, DirectionY);

            // Destroy the power-up after 4 seconds if not collected
            Destroy(_instantiatedPowerUp, 4f);
        }
    }
}
