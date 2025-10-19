using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ManagerPowerUp : MonoBehaviour
{
    public static ManagerPowerUp Instance { get; private set; } // Singleton instance

    public GameObject ShieldPrefab;
    public int QuantityShield;
    public GameObject SpawnLife; // Parent object where "life" items will be spawned
    public GameObject Lifes; // Prefab of the life object
    public List<bool> CanDo; // Flags that enable or disable player abilities (tripple attack, penetrate, damage, etc.)
    public List<bool> CanTimer; // Flags that indicate if a specific timer is active
    public List<float> Timer; // Timers for each power-up
    public List<GameObject> TimerTextObjects; // UI elements to show remaining time of each power-up
    public List<Image> PowerUpsImage; // UI icons of the power-ups

    // Order of List<> elements:
    // 0 = Shield
    // 1 = tripple attack
    // 2 = attack penetrate
    // 3 = attack speed
    // 4 = attack damage

    private void Awake()
    {
        // Singleton pattern: ensures only one instance exists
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
        // Gives the player 3 lives at the beginning of the game
        for (int i = 0; i < 3; i++)
        {
            GetLife();
        }
    }

    private void Update()
    {
        // Continuously update all cooldown timers and Shield UI
        CooldownShield();
        CooldownTrippleAttack();
        CooldownAttackPenetrate();
        CooldownAttackSpeed();
        CooldownAttackDamage();
        Shield();
    }

    public void GetLife()
    {
        PlayerStatus.Instance.Hp++; // Increase player's HP
        // Creates a new life icon at the spawn location, under the designated parent
        Instantiate(Lifes, SpawnLife.transform.position, Quaternion.identity, SpawnLife.transform);
    }

    private void SetImagePowerUp(int index, bool canUse) // Updates the opacity of a power-up icon
    {
        if (canUse)
        {
            // Fully visible (enabled)
            PowerUpsImage[index].color = new Color(PowerUpsImage[index].color.r, PowerUpsImage[index].color.g, PowerUpsImage[index].color.b, 1f);
        }
        else
        {
            // Semi-transparent (disabled)
            PowerUpsImage[index].color = new Color(PowerUpsImage[index].color.r, PowerUpsImage[index].color.g, PowerUpsImage[index].color.b, 0.0784313725490196f);
        }
    }

    private void Shield()
    {
        if (QuantityShield >= 1)
        {
            // Player has Shield → show Shield icon as active and full opacity on text
            SetImagePowerUp(0, true);
            ManagerLevel.Instance.QuantityShieldText.color = new Color(ManagerLevel.Instance.QuantityShieldText.color.r, ManagerLevel.Instance.QuantityShieldText.color.g, ManagerLevel.Instance.QuantityShieldText.color.b, 1f);
        }
        else
        {
            // Player has no Shield → show disabled Shield icon and faded text
            SetImagePowerUp(0, false);
            ManagerLevel.Instance.QuantityShieldText.color = new Color(ManagerLevel.Instance.QuantityShieldText.color.r, ManagerLevel.Instance.QuantityShieldText.color.g, ManagerLevel.Instance.QuantityShieldText.color.b, 0.0667f);
        }
    }

    private void CooldownShield()
    {
        if (CanTimer[0]) // Shield timer active
        {
            TimerTextObjects[0].SetActive(true); // Show Shield timer text
            if (Timer[0] <= 0) // Timer expired
            {
                TimerTextObjects[0].SetActive(false); // Hide Shield timer
                CanTimer[0] = false; // Disable Shield timer
                Timer[0] = 5f; // Reset Shield timer to default duration
            }
            else
            {
                Timer[0] -= Time.deltaTime; // Countdown
            }
        }
    }

    private void CooldownTrippleAttack()
    {
        if (CanTimer[1]) // Tripple Attack timer active
        {
            TimerTextObjects[1].SetActive(true); // Show timer text
            if (Timer[1] <= 0) // Timer expired
            {
                SetImagePowerUp(1, false);
                TimerTextObjects[1].SetActive(false);
                CanTimer[1] = false;
                CanDo[0] = false; // Disable Tripple Attack ability
                Timer[1] = 10; // Reset timer
            }
            else
            {
                SetImagePowerUp(1, true);
                CanDo[0] = true; // Enable Tripple Attack ability
                Timer[1] -= Time.deltaTime;
            }
        }
    }

    private void CooldownAttackPenetrate()
    {
        if (CanTimer[2]) // Attack Penetrate timer active
        {
            TimerTextObjects[2].SetActive(true);
            if (Timer[2] <= 0) // Timer expired
            {
                SetImagePowerUp(2, false);
                TimerTextObjects[2].SetActive(false);
                CanTimer[2] = false;
                CanDo[1] = false; // Disable Penetrate Attack ability
                Timer[2] = 10; // Reset timer
            }
            else
            {
                SetImagePowerUp(2, true);
                CanDo[1] = true; // Enable Penetrate Attack ability
                Timer[2] -= Time.deltaTime;
            }
        }
    }

    private void CooldownAttackSpeed()
    {
        if (CanTimer[3]) // Attack Speed timer active
        {
            TimerTextObjects[3].SetActive(true);
            if (Timer[3] <= 0) // Timer expired
            {
                SetImagePowerUp(3, false);
                TimerTextObjects[3].SetActive(false);
                CanTimer[3] = false;
                PlayerAttack.Instance.AttackSpeed = 0.3f; // Reset to default attack speed
                Timer[3] = 10; // Reset timer
            }
            else
            {
                SetImagePowerUp(3, true);
                PlayerAttack.Instance.AttackSpeed = 0.1f; // Increased attack speed while active
                Timer[3] -= Time.deltaTime;
            }
        }
    }

    private void CooldownAttackDamage()
    {
        if (CanTimer[4]) // Attack Damage timer active
        {
            TimerTextObjects[4].SetActive(true);
            if (Timer[4] <= 0) // Timer expired
            {
                SetImagePowerUp(4, false);
                TimerTextObjects[4].SetActive(false);
                PlayerController.Instance.AttackDamage = 1; // Reset damage to default
                CanTimer[4] = false;
                CanDo[2] = false; // Disable Damage Boost ability
                Timer[4] = 10; // Reset timer
            }
            else
            {
                SetImagePowerUp(4, true);
                PlayerController.Instance.AttackDamage = 2; // Double damage while active
                CanDo[2] = true; // Enable Damage Boost ability
                Timer[4] -= Time.deltaTime;
            }
        }
    }
}