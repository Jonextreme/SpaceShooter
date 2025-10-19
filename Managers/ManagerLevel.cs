using Unity.VisualScripting;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public class ManagerLevel : MonoBehaviour
{
    public static ManagerLevel Instance { get; private set; } // Singleton instance

    [SerializeField] private float QuantityLevelUp; // Points required to level up
    public Text NumberLevelOrLevelText; // UI text for level or record display
    public Text RecordOrLevelText; // UI text showing "Record" when level >= 10
    public Text ScoreText; // UI text for points
    public Text QuantityShieldText; // UI text for Shield quantity
    public Text ShieldTimerText; // UI text for Shield timer
    public Text TrippleAttackTimerText; // UI text for tripple attack timer
    public Text AttackPenetrateTimerText; // UI text for attack penetrate timer
    public Text AttackSpeedTimerText; // UI text for attack speed timer
    public Text AttackDamageTimerText; // UI text for attack damage timer
    public GameObject ParentEverything; // Parent object to enable/disable during victory or pause
    public int Pontos; // Current player points
    public int Level; // Current level

    private void Awake()
    {
        // Singleton pattern: ensures only one instance of ManagerLevel exists
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    private void Start()
    {
        ParentEverything.SetActive(true); // Ensure all gameplay objects are active at start
    }

    void Update()
    {
        UpLevel();    // Check if player should level up
        UpdateUI();   // Refresh UI texts
        Records.Instance.UpdateRecord(); // Update high score or record
    }

    private void UpdateUI() // Updates all UI text elements with current values
    {
        ScoreText.text = Pontos.ToString();

        if (Level < 10) // Display current level if below 10
        {
            NumberLevelOrLevelText.text = Level.ToString();
        }
        else // Display record/highscore if level >= 10
        {
            NumberLevelOrLevelText.text = Records.Instance.Record.ToString();
        }

        // Update Shield quantity and timers for power-ups
        QuantityShieldText.text = ManagerPowerUp.Instance.QuantityShield.ToString();
        ShieldTimerText.text = ((int)ManagerPowerUp.Instance.Timer[0]).ToString();
        TrippleAttackTimerText.text = ((int)ManagerPowerUp.Instance.Timer[1]).ToString();
        AttackPenetrateTimerText.text = ((int)ManagerPowerUp.Instance.Timer[2]).ToString();
        AttackSpeedTimerText.text = ((int)ManagerPowerUp.Instance.Timer[3]).ToString();
        AttackDamageTimerText.text = ((int)ManagerPowerUp.Instance.Timer[4]).ToString();
    }

    private void UpLevel()
    {
        if (Pontos >= QuantityLevelUp)
        {
            QuantityLevelUp *= 1.5f; // Increase points needed for next level by 50%
            Level++;

            if (Level >= 10) // When level reaches 10, switch UI to show "Record"
            {
                RecordOrLevelText.text = "Record";
            }
        }

        if (Level == 7) // Adjust power-up spawn chance at level 7
        {
            ManagerPowerUpsSpawn.Instance.Chance = 60f;
        }
    }

    public void GetPoints(int ponto)
    {
        Pontos += ponto; // Add points to total
    }

    public void Victory()
    {
        Time.timeScale = 0; // Pause the game
        ParentEverything.SetActive(false); // Hide all gameplay objects
        SceneManager.LoadScene("Victory", LoadSceneMode.Additive); // Load Victory scene on top
    }
}
