using UnityEngine;
using UnityEngine.UIElements;

public class Enemy2 : Enemies
{
    [SerializeField] private bool can_move_x = true; // Determines if the enemy can move horizontally
    private PlayerController _player; // Reference to the player
    private float _randomPosition; // Random Y position where horizontal movement starts
    private float _randomVelocityX; // Random horizontal speed

    private void Start()
    {
        _rg = GetComponent<Rigidbody2D>();
        SpriteRenderer = GetComponent<SpriteRenderer>();
        _player = FindAnyObjectByType<PlayerController>(); // Find the player in the scene
        _randomPosition = Random.Range(1f, 4f); // Set random Y threshold for horizontal movement
    }

    private void Update()
    {
        PlayerStatus.Instance.FlashRed(SpriteRenderer); // Flash red if enemy took damage
        Attack(); // Handle enemy attacks
        Movement(); // Handle movement logic
    }

    private void Movement()
    {
        if (can_move_x)
        {
            if (transform.position.y <= _randomPosition) // Once the enemy reaches the random Y position
            {
                _randomVelocityX = Random.Range(1.5f, 3f); // Set random horizontal speed
                if (transform.position.x < 0)
                    _rg.linearVelocity = new Vector2(_randomVelocityX, 0); // Move right if on left side
                else
                    _rg.linearVelocity = new Vector2(-_randomVelocityX, 0); // Move left if on right side

                can_move_x = false; // Stop further horizontal velocity adjustment
            }
            else
            {
                _rg.linearVelocity = new Vector2(0, -_speed); // Move downward until reaching random Y
            }
        }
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

                // Calculate direction toward player
                Vector2 direction = (_player.transform.position - newProjectile.transform.position).normalized;

                // Set projectile velocity
                newProjectile.GetComponent<Rigidbody2D>().linearVelocity = direction * _projectileSpeed;

                // Rotate projectile to face the player
                float Angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                newProjectile.transform.rotation = Quaternion.Euler(new Vector3(0, 0, Angle + 90f));

                // Reset attack timer with random value
                _timerAttack = Random.Range(2f, 5f);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Inverter")) // If collides with object that reverses movement
        {
            _rg.linearVelocity = new Vector2(_rg.linearVelocity.x * -1, 0); // Reverse horizontal direction
        }
        if (collision.CompareTag("Player")) // Collision with player
        {
            PlayerStatus.Instance.ChangePlayerSpriteToRed(); // Flash player red
            TakeDamage(Hp); // Instantly destroy enemy
            SoundManager.Instance.PlaySoundEffects(SoundManager.Instance.explosion_clip, 0.2f);
            PlayerStatus.Instance.TakeDamagePlayer(); // Damage the player
        }
        if (collision.CompareTag("ShieldPlayer")) // Collision with player's Shield
        {
            TakeDamage(Hp); // Instantly destroy enemy
            SoundManager.Instance.PlaySoundEffects(SoundManager.Instance.explosion_clip, 0.2f);
        }
    }
}
