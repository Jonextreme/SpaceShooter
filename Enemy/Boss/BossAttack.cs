using System.Collections.Generic;
using UnityEngine;

public class BossAttack : MonoBehaviour
{
    [SerializeField] private GameObject _projectile1; // Basic projectile
    [SerializeField] private GameObject _projectile2; // Homing projectile
    [SerializeField] private float _projectileSpeed1; // Speed for _projectile1
    [SerializeField] private float _projectileSpeed2; // Speed for _projectile2
    private float _timerAttack1;
    private float _timerAttack2;
    private BossController _bossController;

    public float _cooldownAttack1; // Cooldown for _projectile1
    public float _cooldownAttack2; // Cooldown for _projectile2
    public List<Transform> _positionsProjectile; // Projectile spawn points

    private void Start() => _bossController = GetComponent<BossController>();
    private void Attack1()
    {
        GameObject newProjectile = Instantiate(_projectile2, _positionsProjectile[0].position, Quaternion.identity);
        GameObject otherProjectile = Instantiate(_projectile2, _positionsProjectile[2].position, Quaternion.identity);

        newProjectile.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0, -_projectileSpeed1);
        newProjectile.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0, -_projectileSpeed1);

        _timerAttack1 = _cooldownAttack1;
    }

    // Shoot homing projectile toward player
    private void Attack2()
    {
        GameObject newProjectile = Instantiate(_projectile2, _positionsProjectile[1].position, Quaternion.identity);
        var direction = (PlayerController.Instance.transform.position - newProjectile.transform.position).normalized;
        newProjectile.GetComponent<Rigidbody2D>().linearVelocity = direction * _projectileSpeed1;

        // Rotate projectile to face movement direction
        var angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        newProjectile.transform.rotation = Quaternion.Euler(0, 0, angle + 90);

        // Adjust cooldown based on phase
        if (_bossController.Phase == "Fase2")
            _timerAttack2 = _cooldownAttack2 / 2;
        else
            _timerAttack2 = _cooldownAttack2;
    }

    // Handle cooldown for basic attack
    public void CooldownAttack1()
    {
        if (_timerAttack1 <= 0)
            Attack1();
        else
            _timerAttack1 -= Time.deltaTime;
    }

    // Handle cooldown for homing attack
    public void CooldownAttack2()
    {
        if (_timerAttack2 <= 0)
            Attack2();
        else
            _timerAttack2 -= Time.deltaTime;
    }

}
