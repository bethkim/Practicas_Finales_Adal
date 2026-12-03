using UnityEngine;

/// <summary>
/// Hace parpadear suavemente un grupo de point lights usando ruido Perlin.
/// Cada luz tiene su propio desfase y velocidad para que no parpadeen sincronizadas.
/// Tambien permite apagarlas y encenderlas (por ejemplo, de dia y de noche).
/// </summary>
public class PointLightController : MonoBehaviour
{
    [Header("Luces")]
    [Tooltip("Point lights que van a parpadear.")]
    [SerializeField] private Light[] luces;

    [Header("Parpadeo")]
    [Tooltip("Variacion de intensidad, como fraccion de la intensidad base (0.25 = +-25%).")]
    [SerializeField, Range(0f, 1f)] private float amplitud = 0.25f;
    [Tooltip("Que tan rapido cambia el ruido del parpadeo.")]
    [SerializeField] private float velocidad = 1.5f;

    private float[] intensidadesBase;
    private float[] desfases;
    private float[] velocidades;
    private bool encendidas = true;

    private void Awake()
    {
        if (luces == null)
        {
            luces = new Light[0];
        }

        intensidadesBase = new float[luces.Length];
        desfases = new float[luces.Length];
        velocidades = new float[luces.Length];

        for (int i = 0; i < luces.Length; i++)
        {
            intensidadesBase[i] = luces[i] != null ? luces[i].intensity : 0f;
            desfases[i] = Random.Range(0f, 100f);
            velocidades[i] = velocidad * Random.Range(0.8f, 1.2f);
        }
    }

    private void Update()
    {
        if (!encendidas || luces == null)
        {
            return;
        }

        for (int i = 0; i < luces.Length; i++)
        {
            Light luz = luces[i];
            if (luz == null)
            {
                continue;
            }

            float t = Time.time * velocidades[i] + desfases[i];
            float ruido = Mathf.PerlinNoise(t, desfases[i]);
            float factor = Mathf.Lerp(1f - amplitud, 1f + amplitud, ruido);

            luz.intensity = Mathf.Max(0f, intensidadesBase[i] * factor);
        }
    }

    /// <summary>
    /// Enciende o apaga todas las luces del grupo.
    /// </summary>
    public void SetActivo(bool activo)
    {
        encendidas = activo;

        if (luces == null)
        {
            return;
        }

        foreach (Light luz in luces)
        {
            if (luz != null)
            {
                luz.enabled = activo;
            }
        }
    }
}
