using System.Collections;
using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    [SerializeField] private bool _isPlayerProjectile;
    [SerializeField] private GameObject _impactProjectile;

    private void Start()
    {
        Destroy(gameObject, 20f); // Destroi o projétil automaticamente após 20 segundos
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // ===== Projétil do jogador colidindo com inimigo =====
        if (_isPlayerProjectile)
        {
            if (collision.CompareTag("Enemy"))
            {
                HandleEnemyCollision(collision);
            }
            else if (collision.CompareTag("Boss"))
            {
                HandleBossCollision(collision);
            }
            else if (collision.CompareTag("BossLanding") || collision.CompareTag("DestroyProjectilePlayer"))
            {
                Destroy(gameObject);
            }
        }
        // ===== Projétil inimigo colidindo com jogador =====
        else
        {
            if (collision.CompareTag("Player"))
            {
                PlayerStatus.Instance.ChangePlayerSpriteToRed();
                PlayerStatus.Instance.TakeDamagePlayer();
                Instantiate(_impactProjectile, transform.position, Quaternion.identity);
                Destroy(gameObject);
            }
            else if (collision.CompareTag("PlayerShield"))
            {
                SoundManager.Instance.PlaySoundEffects(SoundManager.Instance.damage_clip, 0.08f);
                Instantiate(_impactProjectile, transform.position, Quaternion.identity);
                Destroy(gameObject);
            }
        }
    }

    private void HandleEnemyCollision(Collider2D collision)
    {
        var enemy = collision.GetComponent<Enemies>();
        if (!enemy) return;

        enemy.SpriteRenderer.color = Color.red;
        SoundManager.Instance.PlaySoundEffects(SoundManager.Instance.damage_clip, 0.08f);
        enemy.TakeDamage(PlayerController.Instance.AttackDamage);
        Instantiate(_impactProjectile, transform.position, Quaternion.identity);

        // Se inimigo morreu
        if (enemy.Hp <= 0)
        {
            ManagerPowerUpsSpawn.Instance.SpawnPowerUps(enemy.transform.position);
            ManagerLevel.Instance.GetPoints(enemy.PontosEnemy);
            SoundManager.Instance.PlaySoundEffects(SoundManager.Instance.explosion_clip, 0.2f);
        }

        // Destrói o projétil se o jogador não tiver o power-up de penetração
        if (!ManagerPowerUp.Instance.CanDo[1])
        {
            Destroy(gameObject);
        }
    }

    private void HandleBossCollision(Collider2D collision)
    {
        var boss = collision.GetComponent<BossController>();
        if (!boss) return;

        boss.SpriteRenderer.color = Color.red;
        SoundManager.Instance.PlaySoundEffects(SoundManager.Instance.damage_clip, 0.08f);
        boss.HpBoss -= PlayerController.Instance.AttackDamage;
        Instantiate(_impactProjectile, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
