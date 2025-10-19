using Unity.VisualScripting;
using UnityEngine;

public class EmemyFollowPlayer : Enemies
{
    private void Start() => SpriteRenderer = GetComponent<SpriteRenderer>(); // Get SpriteRenderer component
    // Update is called once per frame
    void Update()
    {
        PlayerStatus.Instance.FlashRed(SpriteRenderer); // Handles flashing effect when enemy takes damage
        Movement(); // Move enemy toward the player
    }

    void Movement()
    {
        float speed = Random.Range(3f, _speed); // Randomize movement speed between 3 and the enemy's speed
        // Move enemy towards the player's position at the calculated speed
        transform.position = Vector3.MoveTowards(transform.position, PlayerController.Instance.transform.position, speed * Time.deltaTime);

        // Calculate the direction vector from enemy to player
        var direction = PlayerController.Instance.transform.position - transform.position;
        var angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.eulerAngles = new Vector3(0, 0, angle + 270); // Rotate enemy to face the player (adjusted by 270 degrees)
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) // If collides with the player
        {
            PlayerStatus.Instance.ChangePlayerSpriteToRed(); // Flash player red
            TakeDamage(Hp); // Kill the enemy instantly
            SoundManager.Instance.PlaySoundEffects(SoundManager.Instance.explosion_clip, 0.2f);
            PlayerStatus.Instance.TakeDamagePlayer(); // Deal damage to the player
        }
        if (collision.CompareTag("PlayerShield")) // If collides with the player's Shield
        {
            TakeDamage(Hp); // Kill the enemy instantly
            SoundManager.Instance.PlaySoundEffects(SoundManager.Instance.explosion_clip, 0.2f);
        }
    }
}
