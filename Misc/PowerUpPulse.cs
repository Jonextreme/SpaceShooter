using UnityEngine;

public class PowerUpPulse : MonoBehaviour
{
    public float PulseSpeed = 2f;        // Velocidade do pulsar
    public float ScaleAmount = 0.1f;     // Quanto ele cresce/diminui

    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    }

    void Update()
    {
        float pulse = Mathf.Sin(Time.time * PulseSpeed);

        // Escala pulsando
        float scale = 1f + pulse * ScaleAmount;
        transform.localScale = originalScale * scale;
    }
}
