using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossController : MonoBehaviour
{
    public static BossController Instance { get; private set; } // Singleton instance

    [SerializeField] private GameObject _enemyFollow; // Enemy prefab that follows player
    [SerializeField] private Slider _sliderHp; // UI slider for boss HP
    [SerializeField] private Image _fillHp; // Fill image of the slider
    [SerializeField] private float _cooldownSpawnEnemies; // Cooldown for spawning enemies
    [SerializeField] private float _speed; // Boss horizontal speed
    [SerializeField] private float _cooldownPhases; // Time before switching boss phases

    private Rigidbody2D _rg;
    private Animator _animator;
    private BossAttack _bossAttack;

    private int _randomNumber; // Random value to decide initial movement direction
    private bool _bossDeath; // Flag to check if boss is dead

    private float _timerSpawnEnemies;
    private float _timerPhases;
    private float _maxHp;

    public int HpBoss; // Boss health
    [HideInInspector] public string Phase; // Current phase name
    public SpriteRenderer SpriteRenderer; // Sprite renderer for damage flash

    private void Awake()
    {
        // Singleton pattern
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
        _bossAttack = GetComponent<BossAttack>();
        SpriteRenderer = GetComponent<SpriteRenderer>();
        _maxHp = HpBoss; // Cache max HP
        _rg = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();

        _randomNumber = Random.Range(0, 2); // Randomly decide initial movement direction
        if (_randomNumber == 0)
        {
            _speed *= -1; // Reverse horizontal direction
        }
    }

    private void Update()
    {
        PlayerStatus.Instance.FlashRed(SpriteRenderer); // Flash red if boss took damage
        ActiveDeath(); // Check for death
        SliderHp(); // Update HP slider UI
        SwitchFase(); // Run logic of current phase
        CooldownPhases(); // Handle phase timers

        // Boss becomes faster / more aggressive at 1/3 HP
        if (HpBoss == _maxHp / 3)
        {
            _bossAttack._cooldownAttack1 /= 2;
            _bossAttack._cooldownAttack2 /= 1.5f;
            _cooldownSpawnEnemies /= 2;
        }
    }

    // Execute behavior based on current phase
    private void SwitchFase()
    {
        switch (Phase)
        {
            case "Phase1":
                Phase1();
                break;
            case "Phase2":
                Phase2();
                break;
            case "Phase3":
                Phase3();
                break;
            default:
                break;
        }
    }

    // Randomly select a phase and set its duration
    private void PhasesControl()
    {
        int randomNumber = Random.Range(0, 3);
        switch (randomNumber)
        {
            case 0:
                Phase = "Phase1";
                _timerPhases = _cooldownPhases;
                break;
            case 1:
                Phase = "Phase2";
                _timerPhases = _cooldownPhases * 2; 
                break;
            case 2:
                Phase = "Phase3";
                _timerPhases = _cooldownPhases * 3;
                break;
        }
    }

    // Update HP slider UI
    void SliderHp()
    {
        _sliderHp.value = HpBoss / _maxHp;
        _fillHp.color = new Color(1f, _sliderHp.value, 0f, 1f); // Color transitions from red to yellow
    }

    // Phase 1 behavior: horizontal movement and basic attacks
    void Phase1()
    {
        _rg.linearVelocity = new Vector2(_speed, 0);
        _bossAttack.CooldownAttack1(); // Shoot basic projectiles
        CooldownSpawnEnemies(); // Spawn minions
    }

    // Phase 2 behavior: stationary, shoots homing projectile and downward side shots
    void Phase2()
    {
        _rg.linearVelocity = Vector2.zero;
        _bossAttack.CooldownAttack2(); // Shoot homing projectile
    }

    // Phase 3 behavior: combination of phase 1 & 2
    void Phase3()
    {
        _rg.linearVelocity = Vector2.zero;
        _bossAttack.CooldownAttack1();
        _bossAttack.CooldownAttack2();
    }

    // Spawn two minions that follow the player
    void SpawnEnemies()
    {
        Instantiate(_enemyFollow, _bossAttack._positionsProjectile[3].position, Quaternion.identity);
        Instantiate(_enemyFollow, _bossAttack._positionsProjectile[4].position, Quaternion.identity);
        _timerSpawnEnemies = _cooldownSpawnEnemies;
    }

    // Handle cooldown for spawning enemies
    void CooldownSpawnEnemies()
    {
        if (_timerSpawnEnemies <= 0)
            SpawnEnemies();
        else
            _timerSpawnEnemies -= Time.deltaTime;
    }

    // Handle cooldown for phase switching
    void CooldownPhases()
    {
        if (_timerPhases <= 0)
            PhasesControl();
        else
            _timerPhases -= Time.deltaTime;
    }

    // Trigger boss death sequence
    void ActiveDeath()
    {
        if (HpBoss <= 0 && !_bossDeath)
        {
            _animator.SetTrigger("death");
            StartCoroutine(SoundManager.Instance.music_fade_out());
            _bossDeath = true;
        }
    }

    public void Death()
    {
        SoundManager.Instance.sounds_effects.Stop(); // Stop all sound effects
    }

    public void Destroy()
    {
        Invoke("Victory2", 1f);
        Invoke("Destroy2", 2f);
    }

    private void Destroy2()
    {
        Destroy(gameObject); // Remove boss object
    }

    void Victory2()
    {
        ManagerLevel.Instance.Victory(); // Trigger victory logic
        ManagerSpawnEnemy.Instance.level_text_gameobject.SetActive(true); // Show level text
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Reverse"))
        {
            _speed *= -1; // Reverse horizontal movement when hitting inverter
        }
    }
}
