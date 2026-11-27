using UnityEngine;

public class FlipLighting : MonoBehaviour
{
    public Light mainLight;
    public Color colorA = new Color(1f, 0.96f, 0.84f);
    public float intensityA = 1f;
    public Color colorB = new Color(0.45f, 0.55f, 0.95f);
    public float intensityB = 0.6f;
    public bool logDot = true;

    bool styleB = false;
    bool wasUpsideDown = false;
    Camera cam;
    float nextLog = 0f;

    void Start()
    {
        Apply();
    }

    void Update()
    {
        if (mainLight == null) return;
        if (cam == null)
        {
            cam = Camera.main;
            if (cam == null) cam = FindObjectOfType<Camera>();
            if (cam == null) return;
        }

        float dot = Vector3.Dot(transform.up, cam.transform.up);

        if (logDot && Time.time > nextLog)
        {
            Debug.Log("flip dot: " + dot.ToString("F2"));
            nextLog = Time.time + 1f;
        }

        if (dot < -0.3f)
        {
            wasUpsideDown = true;
        }
        else if (dot > 0.3f && wasUpsideDown)
        {
            wasUpsideDown = false;
            styleB = !styleB;
            Apply();
        }
    }

    void Apply()
    {
        mainLight.color = styleB ? colorB : colorA;
        mainLight.intensity = styleB ? intensityB : intensityA;
    }
}