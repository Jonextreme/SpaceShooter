using UnityEngine;

public class Enemies : MonoBehaviour
{
    [SerializeField] protected float _speed; // Movement speed of the enemy
    [SerializeField] protected GameObject _explosion; // Explosion prefab to instantiate on death
    [SerializeField] protected GameObject _projectileEnemy; // Enemy projectile prefab
    [SerializeField] protected float _projectileSpeed; // Speed of the enemy projectile
    [SerializeField] protected Transform _spawnProjectile; // Spawn point for enemy projectiles

    [SerializeField] public int PontosEnemy; // Points awarded for killing this enemy
    [SerializeField] public int Hp; // Enemy health points

    protected float _timerAttack; // Countdown for the next attack
    protected bool _isDead = false; // Tracks if the enemy is already dead
    protected Rigidbody2D _rg; // Rigidbody component for movement

    [HideInInspector] public SpriteRenderer SpriteRenderer; // SpriteRenderer of the enemy

    protected void DeathEnemy()
    {
        if (_isDead) // Do nothing if the enemy is already dead
        {
            return;
        }
        _isDead = true; // Mark enemy as dead
        ManagerSpawnEnemy.Instance.enemies_vivos--; // Decrease the count of alive enemies
        Instantiate(_explosion, transform.position, Quaternion.identity); // Instantiate explosion at enemy position
        Destroy(gameObject); // Destroy the enemy object
    }

    public void TakeDamage(int damage)
    {
        Hp -= damage; // Subtract damage from enemy HP
        if (Hp <= 0) // If HP reaches 0 or below, trigger death
        {
            DeathEnemy();
        }
    }
}
