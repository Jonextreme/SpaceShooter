using UnityEngine;

public class Enemy1 : Enemies
{
    private void Start()
    {
        _rg = GetComponent<Rigidbody2D>(); // Get Rigidbody2D component
        SpriteRenderer = GetComponent<SpriteRenderer>(); // Get SpriteRenderer component
        Movement(); // Initialize movement
    }

    private void Update()
    {
        PlayerStatus.Instance.FlashRed(SpriteRenderer); // Flash red if enemy took damage
        Attack(); // Handle enemy attacks
    }

    private void Movement()
    {
        _rg.linearVelocity = new Vector2(0, -_speed); // Constant downward movement
    }

    private void Attack()
    {
        bool isScreen = GetComponent<SpriteRenderer>().isVisible; // Check if enemy is visible on screen
        if (isScreen)
        {
            _timerAttack -= Time.deltaTime; // Countdown for next attack
            if (_timerAttack <= 0)
            {
                // Instantiate a projectile
                GameObject newProjectile = Instantiate(_projectileEnemy, _spawnProjectile.position, Quaternion.identity);

                // Move projectile straight down
                newProjectile.GetComponent<Rigidbody2D>().linearVelocity = new Vector3(0, -_projectileSpeed, 0);

                // Reset attack timer to a random value between 1 and 3 seconds
                _timerAttack = Random.Range(1f, 3f);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) // Collision with player
        {
            PlayerStatus.Instance.ChangePlayerSpriteToRed(); // Flash player red
            TakeDamage(Hp); // Instantly destroy enemy
            SoundManager.Instance.PlaySoundEffects(SoundManager.Instance.explosion_clip, 0.2f);
            PlayerStatus.Instance.TakeDamagePlayer(); // Damage the player
        }
        if (collision.CompareTag("PlayerShield")) // Collision with player's Shield
        {
            TakeDamage(Hp); // Instantly destroy enemy
            SoundManager.Instance.PlaySoundEffects(SoundManager.Instance.explosion_clip, 0.2f);
        }
    }
}
