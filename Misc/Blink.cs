using UnityEngine;

public class BlinkAndDestroy2D : MonoBehaviour
{
    [Header("Timing Settings")]
    public float TimeToDestroy = 4f;          // Total lifetime before destruction
    public float NormalBlinkSpeed = 0.5f;     // Blink speed when > 2 seconds left
    public float FastBlinkSpeed = 0.1f;      // Blink speed when <= 1 second left

    private float _timer = 0f;                 // Internal timer
    private SpriteRenderer _spriteRenderer;
    private Color _originalColor;
    private float _blinkSpeed;

    void Start()
    {
        // Pega todos os objetos do tipo MeuScript na cena

        // Get the SpriteRenderer component
        _spriteRenderer = GetComponent<SpriteRenderer>();
        if (_spriteRenderer == null)
        {
            Debug.LogError("No SpriteRenderer found on this object!");
            enabled = false;
            return;
        }

        _originalColor = _spriteRenderer.color; // Save original color
    }

    private void Update()
    {
        _timer += Time.deltaTime;              // Increment timer
        float timeLeft = TimeToDestroy - _timer;

        // Determine blink speed based on remaining time
        if (timeLeft > 2f)
        {
            // Do nothing, maintain normal blink speed
            _blinkSpeed = NormalBlinkSpeed;
        }
        else if (timeLeft > 1f)
        {
            // Between 2 and 1 seconds, gradually speed up blinking
            // t = 1 when timeLeft = 2, t = 0 when timeLeft = 1
            float t = Mathf.InverseLerp(2f, 1f, timeLeft);
            _blinkSpeed = Mathf.Lerp(FastBlinkSpeed, NormalBlinkSpeed, t);
        }
        else
        {
            // Last second, blink fast
            _blinkSpeed = FastBlinkSpeed;
        }

        // Blink effect: toggle alpha based on current time
        if (Time.time % (_blinkSpeed * 2) < _blinkSpeed)
        {
            SetAlpha(0f); // Invisible
        }
        else
        {
            SetAlpha(1f); // Visible
        }

        // Destroy the object when timer exceeds lifetime
        if (_timer >= TimeToDestroy)
        {
            Destroy(gameObject);
        }
    }

    // Helper function to set sprite alpha
    void SetAlpha(float alpha)
    {
        Color c = _originalColor;
        c.a = alpha;
        _spriteRenderer.color = c;
    }
}
