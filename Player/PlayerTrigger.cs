using UnityEngine;

public class PlayerTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision) // Trigger called when the player touches a 2D collider marked as a trigger
    {
        if (collision.CompareTag("Shield")) // If the player collides with the Shield power-up
        {
            ManagerPowerUp.Instance.QuantityShield++; // Increase the amount of shields the player has
            SoundManager.Instance.PlaySoundEffects(SoundManager.Instance.power_up_clip, 0.3f); // Play power-up sound effect
            Destroy(collision.gameObject); // Remove the power-up object from the scene
        }

        if (collision.CompareTag("TrippleAttack")) // If the player collides with the TrippleAttack power-up
        {
            if (ManagerPowerUp.Instance.CanTimer[1]) // If TrippleAttack is already active
            {
                ManagerPowerUp.Instance.Timer[1] += 10f; // Extend the duration of the active TrippleAttack
            }
            ManagerPowerUp.Instance.CanTimer[1] = true; // Start or refresh the TrippleAttack timer
            SoundManager.Instance.PlaySoundEffects(SoundManager.Instance.power_up_clip, 0.3f);
            Destroy(collision.gameObject);
        }

        if (collision.CompareTag("AttackPenetrate")) // If the player collides with the AttackPenetrate power-up
        {
            if (ManagerPowerUp.Instance.CanTimer[2]) // If AttackPenetrate is already active
            {
                ManagerPowerUp.Instance.Timer[2] += 10f; // Extend the duration of AttackPenetrate
            }
            ManagerPowerUp.Instance.CanTimer[2] = true; // Start or refresh the AttackPenetrate timer
            SoundManager.Instance.PlaySoundEffects(SoundManager.Instance.power_up_clip, 0.3f);
            Destroy(collision.gameObject);
        }

        if (collision.CompareTag("AttackSpeed")) // If the player collides with the AttackSpeed power-up
        {
            if (ManagerPowerUp.Instance.CanTimer[3]) // If AttackSpeed is already active
            {
                ManagerPowerUp.Instance.Timer[3] += 10f; // Extend the duration of AttackSpeed
            }
            ManagerPowerUp.Instance.CanTimer[3] = true; // Start or refresh the AttackSpeed timer
            SoundManager.Instance.PlaySoundEffects(SoundManager.Instance.power_up_clip, 0.3f);
            Destroy(collision.gameObject);
        }

        if (collision.CompareTag("AttackDamage")) // If the player collides with the AttackDamage power-up
        {
            if (ManagerPowerUp.Instance.CanTimer[4]) // If AttackDamage is already active
            {
                ManagerPowerUp.Instance.Timer[4] += 10f; // Extend the duration of AttackDamage
            }
            ManagerPowerUp.Instance.CanTimer[4] = true; // Start or refresh the AttackDamage timer
            SoundManager.Instance.PlaySoundEffects(SoundManager.Instance.power_up_clip, 0.3f);
            Destroy(collision.gameObject);
        }

        if (collision.CompareTag("Life")) // If the player collides with the Life power-up
        {
            ManagerPowerUp.Instance.GetLife(); // Call method to increase player’s life
            SoundManager.Instance.PlaySoundEffects(SoundManager.Instance.power_up_clip, 0.3f);
            Destroy(collision.gameObject);
        }
    }
}