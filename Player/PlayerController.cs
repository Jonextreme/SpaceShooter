using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; } // Singleton instance

    [SerializeField] private float _speed; // Player movement speed
    [SerializeField] private float[] _limits; // 0 = X limit, 1 = Y limit
    [SerializeField] private GameObject _canvasPause; // Pause menu UI
    [SerializeField] private Rigidbody2D _rg;
    private float _horizontal;
    private float _vertical;
    private GameObject _newShield; // Reference to currently active shield
    public int AttackDamage; // Modified when power-ups are active

#if UNITY_EDITOR
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void LoadSceneMenu()
    {
        // Ensures the game always starts from the "Menu" scene when playing inside the Unity Editor
        if (SceneManager.GetActiveScene().name != "Menu")
        {
            SceneManager.LoadScene("Menu");
        }
    }
#endif

    private void Awake()
    {
        // Singleton pattern: ensures only one instance of PlayerController exists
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
        _rg = GetComponent<Rigidbody2D>(); // Cache Rigidbody2D for movement
        SoundManager.Instance.music_fade_in(); // Fade-in effect for background music
        SoundManager.Instance.ambient_sound.clip = SoundManager.Instance.music_initial; // Set initial music track
        SoundManager.Instance.PlayMusic(0.05f); // Start playing music at low volume
    }

    private void Update()
    {
        Movement();
        LimitesMovement(); // Keep player inside boundaries
        ActiveShield();    // Check for shield activation
        Pause();           // Check for pause/unpause
    }

    private void Movement()
    {
        // Get movement input from player
        _horizontal = Input.GetAxisRaw("Horizontal");
        _vertical = Input.GetAxisRaw("Vertical");

        // Apply velocity normalized so diagonal movement isn't faster
        _rg.linearVelocity = new Vector2(_horizontal, _vertical).normalized * _speed;
    }

    private void LimitesMovement() // Clamp player position within the defined area
    {
        float X = Mathf.Clamp(transform.position.x, -_limits[0], _limits[0]);
        float Y = Mathf.Clamp(transform.position.y, -_limits[1], _limits[1]);
        transform.position = new Vector2(X, Y);
    }

    private void Pause()
    {
        bool isPaused = _canvasPause.activeSelf;

        // If pressing E or ESC → toggle pause menu
        if ((Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape)) && !isPaused)
        {
            _canvasPause.SetActive(true); // Show pause menu
            SoundManager.Instance.sounds_effects.Pause(); // Pause all SFX
            Time.timeScale = 0; // Freeze game
        }
        else if ((Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape)) && isPaused)
        {
            SoundManager.Instance.sounds_effects.UnPause(); // Resume all SFX
            _canvasPause.SetActive(false); // Hide pause menu
            Time.timeScale = 1; // Resume game
        }
    }

    private void ActiveShield()
    {
        if (Input.GetKeyDown(KeyCode.R) || Input.GetMouseButtonDown(1)) // Activate shield on R or Right Mouse Button
        {
            if (ManagerPowerUp.Instance.QuantityShield >= 1 && _newShield == null) // Player has at least 1 shield and no active shield
            {
                // Instantiate shield at player's position as a child of player
                _newShield = Instantiate(ManagerPowerUp.Instance.ShieldPrefab, transform.position, Quaternion.identity, transform);
                SoundManager.Instance.PlaySoundEffects(SoundManager.Instance.escudo_clip, 0.1f);

                Destroy(_newShield, 5f); // Shield lasts for 5 seconds
                ManagerPowerUp.Instance.QuantityShield--; // Reduce shield count
                ManagerPowerUp.Instance.CanTimer[0] = true; // Activate shield timer
            }
        }
    }
}
