using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerStatus : MonoBehaviour
{
    public static PlayerStatus Instance { get; private set; } // Singleton instance

    [SerializeField] private GameObject _explosion; // Explosion prefab when player dies
    private SpriteRenderer _spriteRenderer;
    public int Hp; // Player health points

    private void Awake()
    {
        // Singleton pattern: ensures only one instance of PlayerStatus exists
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    void Start() => _spriteRenderer = GetComponent<SpriteRenderer>(); // Cache SpriteRenderer

    void Update()
    {
        FlashRed(_spriteRenderer); // Handles damage flash effect
        DeathPlayer();             // Checks if player should die
    }

    public void TakeDamagePlayer()
    {
        Hp--; // Decrease HP
        SoundManager.Instance.PlaySoundEffects(SoundManager.Instance.take_damage_player_clip, 0.5f);

        // Removes one life icon from the UI if available
        Transform vidasPai = ManagerPowerUp.Instance.SpawnLife.transform;
        if (vidasPai.childCount > 0)
        {
            Destroy(vidasPai.GetChild(0).gameObject); // Destroy first child (life icon)
        }
    }

    private void DeathPlayer()
    {
        var sp = GetComponent<SpriteRenderer>();
        // If HP is 0 or less and the sprite is still visible
        if (Hp <= 0 && sp.enabled)
        {
            sp.enabled = false; // Hide player sprite
            PlayerAttack.Instance.TimerAttack = 10000; // Prevent further attacks
            Instantiate(_explosion, transform.position, Quaternion.identity); // Create explosion effect
            SoundManager.Instance.PlaySoundEffects(SoundManager.Instance.explosion_clip, 1);
            Invoke("GameOver", 0.6f); // Wait for explosion animation before switching scene
        }
    }

    private void GameOver()
    {
        SceneManager.LoadScene("GameOver"); // Load Game Over screen
    }

    public void FlashRed(SpriteRenderer sp)
    {
        // Gradually lerp sprite color back to white if it's not already
        Color cor;
        var t = 0f;
        if (sp.color != Color.white)
        {
            t += Time.deltaTime * 6;
            cor = Color.Lerp(sp.color, Color.white, t);
            sp.color = cor;
        }
    }

    public void ChangePlayerSpriteToRed()
    {
        if (_spriteRenderer == null) return;
        _spriteRenderer.color = Color.red; // Flash red when hit
    }
}
