using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class FloorTile : MonoBehaviour
{
    public Renderer tileRenderer;                       // auto-found if left empty
    public Color glowColor = new Color(1f, 0.8f, 0.2f);
    public float glowIntensity = 3f;
    public float fadeSpeed = 6f;                        // higher = snappier glow


    public event Action<FloorTile> Stepped;
    public bool IsLit { get; private set; }

    private Material mat;
    private float current;                              // 0 = dark, 1 = fully glowing
    private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

    private void Awake()
    {
        if (tileRenderer == null) tileRenderer = GetComponentInChildren<Renderer>();
        mat = tileRenderer.material;                    // per-tile copy so they glow independently
        mat.EnableKeyword("_EMISSION");
        Apply(0f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            Stepped?.Invoke(this);
    }

    public void SetLit(bool lit) { IsLit = lit; }

    private void Update()
    {
        float target = IsLit ? 1f : 0f;
        if (Mathf.Approximately(current, target)) return;

        current = Mathf.MoveTowards(current, target, fadeSpeed * Time.deltaTime);
        Apply(current);
    }

    private void Apply(float t)
    {
        mat.SetColor(EmissionColor, glowColor * (glowIntensity * t));
    }
}