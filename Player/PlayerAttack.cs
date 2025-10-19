using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public static PlayerAttack Instance { get; private set; } // Singleton instance

    [SerializeField] private GameObject[] _trailProjectile; // 0 = Normal trail, 1 = Buffed trail
    [SerializeField] private GameObject[] _projectiles; // 0 = Normal projectile, 1 = Buffed projectile
    [SerializeField] private Transform[] _projectileSpawns; // 0 = Middle, 1 and 2 = Side positions (for tripple attack)
    [SerializeField] private float _projectileSpeed;
    [HideInInspector] public float TimerAttack; // Time left until the next attack is allowed
    public float AttackSpeed; // Delay between attacks (lower = faster)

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

    private void Update()
    {
        IsAttack(); // Constantly check if the player is trying to attack
    }

    private void Attack(Vector3 Position, GameObject Projectile, AudioClip Clip, float Volume)
    {
        // Instantiate projectile at the given position
        GameObject newProjectile = Instantiate(Projectile, Position, Quaternion.identity);

        // If "Attack Penetration" power-up is active → attach a trail effect
        if (ManagerPowerUp.Instance.CanDo[1])
        {
            if (ManagerPowerUp.Instance.CanDo[2]) // If "Attack Damage" is also active → use buffed trail
            {
                Instantiate(_trailProjectile[1], Position, Quaternion.identity, newProjectile.transform);
            }
            else // Otherwise → use normal trail
            {
                Instantiate(_trailProjectile[0], Position, Quaternion.identity, newProjectile.transform);
            }
        }

        // Play attack sound (can be null for side projectiles in tripple attack)
        SoundManager.Instance.PlaySoundEffects(Clip, Volume);

        // Give movement to the projectile
        var rgNewProjectile = newProjectile.GetComponent<Rigidbody2D>();
        rgNewProjectile.linearVelocity = new Vector3(rgNewProjectile.linearVelocity.x, _projectileSpeed, 0);

        // Reset attack cooldown
        TimerAttack = AttackSpeed;
    }

    private void IsAttack()
    {
        TimerAttack -= Time.deltaTime; // Count down until next attack is allowed

        // Local references for readability
        GameObject projectile;
        bool attackDamagePowerUp = ManagerPowerUp.Instance.CanDo[2];
        bool trippleAttackPowerUp = ManagerPowerUp.Instance.CanDo[0];
        bool attackPenetratePowerUp = ManagerPowerUp.Instance.CanDo[1];
        float volume = 0.1f;
        AudioClip clipAttack = SoundManager.Instance.attack_player_clip;

        // Attack conditions → timer finished AND player pressing Space or Left Mouse Button
        if (TimerAttack <= 0 && (Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0)))
        {
            if (attackDamagePowerUp) // If damage buff active
            {
                projectile = _projectiles[1]; // Use buffed projectile
                volume = 0.03f; // Louder attack sound
                clipAttack = SoundManager.Instance.attack_player_clip_buffado; // Buffed attack clip
            }
            else // Normal attack
            {
                volume = 0.01f;
                projectile = _projectiles[0];
                clipAttack = SoundManager.Instance.attack_player_clip;
            }

            // Fire the main projectile
            Attack(_projectileSpawns[0].position, projectile, clipAttack, volume);

            // If "Tripple Attack" power-up active → fire two additional projectiles
            if (trippleAttackPowerUp)
            {
                Attack(_projectileSpawns[1].position, projectile, null, volume); // No sound for extra projectiles
                Attack(_projectileSpawns[2].position, projectile, null, volume);
            }
        }
    }
}