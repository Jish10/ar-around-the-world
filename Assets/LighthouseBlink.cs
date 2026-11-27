using UnityEngine;

public class LighthouseBlink : MonoBehaviour
{
    public float period = 5f;          // intervalo entre clarões (segundos)
    public float flashDuration = 0.5f; // duração de cada clarão
    public float maxIntensity = 3f;

    Light lampLight;

    void Awake()
    {
        lampLight = GetComponent<Light>();
    }

    void Update()
    {
        float t = Time.time % period;
        lampLight.intensity = (t < flashDuration) ? maxIntensity : 0f;
    }
}