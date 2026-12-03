using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Cambia entre dia y noche al hacer clic (con la mira) sobre los cubos Six y Seven.
/// Tambien apaga las point lights de dia y las enciende de noche.
/// </summary>
public class SolController : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("Directional Light que hace de sol.")]
    [SerializeField] private Light sol;
    [Tooltip("Cubo que activa el dia (Seven).")]
    [SerializeField] private Transform cuboDia;
    [Tooltip("Cubo que activa la noche (Six).")]
    [SerializeField] private Transform cuboNoche;
    [Tooltip("Camara desde la que se lanza el rayo de la mira.")]
    [SerializeField] private Camera camara;
    [Tooltip("Controlador de las point lights (se apagan de dia y se encienden de noche).")]
    [SerializeField] private PointLightController lucesPuntuales;

    [Header("Musica")]
    [Tooltip("AudioSource con la musica de dia. Si queda vacio se busca el objeto 'DayMusic'.")]
    [SerializeField] private AudioSource musicaDia;
    [Tooltip("AudioSource con la musica de noche. Si queda vacio se busca el objeto 'LiminalMusic'.")]
    [SerializeField] private AudioSource musicaNoche;
    [Tooltip("Duracion del fundido entre canciones, en segundos.")]
    [SerializeField, Min(0f)] private float duracionFundidoMusica = 1.5f;

    [Header("Dia")]
    [SerializeField] private Color colorDia = new Color(1f, 0.95686275f, 0.8392157f);
    [SerializeField] private float intensidadDia = 1f;
    [SerializeField] private Vector3 rotacionDia = new Vector3(15.729f, -28.522f, -4.471f);
    [SerializeField] private float ambienteDia = 1f;
    [SerializeField] private float exposicionDia = 1f;
    [SerializeField] private bool nieblaDia = false;

    [Header("Noche")]
    [SerializeField] private Color colorNoche = new Color(0.35f, 0.45f, 0.8f);
    [SerializeField] private float intensidadNoche = 0.05f;
    [SerializeField] private Vector3 rotacionNoche = new Vector3(50f, 150f, 0f);
    [SerializeField] private float ambienteNoche = 0.15f;
    [SerializeField] private float exposicionNoche = 0.25f;
    [SerializeField] private bool nieblaNoche = true;
    [SerializeField] private Color colorNieblaNoche = new Color(0.05f, 0.07f, 0.12f);
    [SerializeField] private float densidadNieblaNoche = 0.02f;

    [Header("Transicion")]
    [SerializeField] private float duracionTransicion = 1.5f;
    [Tooltip("Si esta activo, la escena empieza de noche; si no, empieza de dia.")]
    [SerializeField] private bool empezarDeNoche = false;

    [Header("Click")]
    [Tooltip("Distancia maxima a la que se puede clic un cubo.")]
    [SerializeField] private float distanciaMaxima = 10f;

    private Coroutine transicion;
    private bool tieneExposicion;
    private bool nieblaOriginal;
    private Color colorNieblaOriginal;
    private float densidadNieblaOriginal;

    private Coroutine fundidoMusica;
    private float volumenDia;
    private float volumenNoche;
    private bool musicaEsNoche;
    private bool musicaTieneEstado;

    private void Awake()
    {
        if (sol == null)
        {
            sol = GetComponent<Light>();
        }

        if (camara == null)
        {
            camara = Camera.main;
        }

        // Guardamos el estado original de la niebla para poder volver a el de dia.
        nieblaOriginal = RenderSettings.fog;
        colorNieblaOriginal = RenderSettings.fogColor;
        densidadNieblaOriginal = RenderSettings.fogDensity;

        // El skybox se clona para no modificar el material original del proyecto.
        if (RenderSettings.skybox != null && RenderSettings.skybox.HasProperty("_Exposure"))
        {
            RenderSettings.skybox = new Material(RenderSettings.skybox);
            tieneExposicion = true;
        }

        // Música: si no está asignada en el Inspector, se buscan los objetos por nombre.
        if (musicaDia == null)
        {
            musicaDia = BuscarAudio("DayMusic");
        }

        if (musicaNoche == null)
        {
            musicaNoche = BuscarAudio("LiminalMusic");
        }

        ConfigurarMusica(musicaDia, out volumenDia);
        ConfigurarMusica(musicaNoche, out volumenNoche);
    }

    private void Start()
    {
        AplicarEstado(empezarDeNoche);
    }

    private void Update()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
        {
            return;
        }

        DetectarClic();
    }

    private void DetectarClic()
    {
        if (camara == null)
        {
            return;
        }

        // Raycast desde el centro de la pantalla (la mira).
        Ray rayo = new Ray(camara.transform.position, camara.transform.forward);

        if (!Physics.Raycast(rayo, out RaycastHit impacto, distanciaMaxima, ~0, QueryTriggerInteraction.Ignore))
        {
            return;
        }

        // Ignoramos el propio jugador, por si el rayo empieza dentro de su collider.
        if (impacto.transform.IsChildOf(camara.transform.root))
        {
            return;
        }

        if (impacto.transform == cuboDia)
        {
            IrADia();
        }
        else if (impacto.transform == cuboNoche)
        {
            IrANoche();
        }
    }

    public void IrADia()
    {
        IniciarTransicion(false);
    }

    public void IrANoche()
    {
        IniciarTransicion(true);
    }

    private void IniciarTransicion(bool noche)
    {
        // Las point lights y la música cambian de estado en el momento del clic.
        if (lucesPuntuales != null)
        {
            lucesPuntuales.SetActivo(noche);
        }

        SetMusica(noche);

        if (transicion != null)
        {
            StopCoroutine(transicion);
        }

        transicion = StartCoroutine(Transicionar(noche));
    }

    private IEnumerator Transicionar(bool noche)
    {
        // Estado actual, punto de partida de la transicion.
        Color colorInicial = sol != null ? sol.color : Color.white;
        float intensidadInicial = sol != null ? sol.intensity : 0f;
        Quaternion rotacionInicial = sol != null ? sol.transform.rotation : Quaternion.identity;
        float ambienteInicial = RenderSettings.ambientIntensity;
        float exposicionInicial = tieneExposicion ? RenderSettings.skybox.GetFloat("_Exposure") : 0f;
        bool nieblaInicial = RenderSettings.fog;
        Color colorNieblaInicial = RenderSettings.fogColor;
        float densidadInicial = RenderSettings.fogDensity;

        // Estado destino.
        Color colorFinal = noche ? colorNoche : colorDia;
        float intensidadFinal = noche ? intensidadNoche : intensidadDia;
        Quaternion rotacionFinal = Quaternion.Euler(noche ? rotacionNoche : rotacionDia);
        float ambienteFinal = noche ? ambienteNoche : ambienteDia;
        float exposicionFinal = noche ? exposicionNoche : exposicionDia;
        bool nieblaFinal = noche ? nieblaNoche : nieblaDia;
        Color colorNieblaFinal = noche ? colorNieblaNoche : colorNieblaOriginal;
        float densidadFinal = noche ? densidadNieblaNoche : densidadNieblaOriginal;

        float duracion = Mathf.Max(0.01f, duracionTransicion);
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / duracion;
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));

            if (sol != null)
            {
                sol.color = Color.Lerp(colorInicial, colorFinal, k);
                sol.intensity = Mathf.Lerp(intensidadInicial, intensidadFinal, k);
                sol.transform.rotation = Quaternion.Slerp(rotacionInicial, rotacionFinal, k);
            }

            RenderSettings.ambientIntensity = Mathf.Lerp(ambienteInicial, ambienteFinal, k);

            if (tieneExposicion)
            {
                RenderSettings.skybox.SetFloat("_Exposure", Mathf.Lerp(exposicionInicial, exposicionFinal, k));
            }

            // La niebla se mantiene encendida mientras alguno de los dos estados la use.
            RenderSettings.fog = nieblaInicial || nieblaFinal;
            if (RenderSettings.fog)
            {
                RenderSettings.fogColor = Color.Lerp(colorNieblaInicial, colorNieblaFinal, k);
                RenderSettings.fogDensity = Mathf.Lerp(densidadInicial, densidadFinal, k);
            }

            yield return null;
        }

        // Nos aseguramos de terminar exactamente en el estado pedido.
        AplicarEstado(noche);
        transicion = null;
    }

    private void AplicarEstado(bool noche)
    {
        if (sol != null)
        {
            sol.color = noche ? colorNoche : colorDia;
            sol.intensity = noche ? intensidadNoche : intensidadDia;
            sol.transform.rotation = Quaternion.Euler(noche ? rotacionNoche : rotacionDia);
        }

        RenderSettings.ambientIntensity = noche ? ambienteNoche : ambienteDia;

        if (tieneExposicion)
        {
            RenderSettings.skybox.SetFloat("_Exposure", noche ? exposicionNoche : exposicionDia);
        }

        RenderSettings.fog = noche ? nieblaNoche : nieblaDia;
        if (RenderSettings.fog)
        {
            RenderSettings.fogColor = noche ? colorNieblaNoche : colorNieblaOriginal;
            RenderSettings.fogDensity = noche ? densidadNieblaNoche : densidadNieblaOriginal;
        }

        if (lucesPuntuales != null)
        {
            lucesPuntuales.SetActivo(noche);
        }

        SetMusica(noche);
    }

    private static AudioSource BuscarAudio(string nombre)
    {
        GameObject objeto = GameObject.Find(nombre);
        return objeto != null ? objeto.GetComponent<AudioSource>() : null;
    }

    private static void ConfigurarMusica(AudioSource fuente, out float volumen)
    {
        volumen = 0f;

        if (fuente == null)
        {
            return;
        }

        // Guardamos el volumen configurado y dejamos la fuente lista para controlarla.
        volumen = fuente.volume;
        fuente.loop = true;
        fuente.playOnAwake = false;
        fuente.Stop();
        fuente.volume = 0f;
    }

    private void SetMusica(bool noche)
    {
        if (musicaTieneEstado && musicaEsNoche == noche)
        {
            return;
        }

        musicaTieneEstado = true;
        musicaEsNoche = noche;

        if (fundidoMusica != null)
        {
            StopCoroutine(fundidoMusica);
        }

        fundidoMusica = StartCoroutine(FundirMusica(noche));
    }

    private IEnumerator FundirMusica(bool noche)
    {
        AudioSource entra = noche ? musicaNoche : musicaDia;
        AudioSource sale = noche ? musicaDia : musicaNoche;
        float volumenEntra = noche ? volumenNoche : volumenDia;

        if (entra == null)
        {
            if (sale != null)
            {
                sale.volume = 0f;
                sale.Stop();
            }

            fundidoMusica = null;
            yield break;
        }

        if (entra.clip != null && !entra.isPlaying)
        {
            entra.Play();
        }

        float volumenSaleInicial = sale != null ? sale.volume : 0f;
        float volumenEntraInicial = entra.volume;
        float duracion = Mathf.Max(0.01f, duracionFundidoMusica);
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / duracion;
            float k = Mathf.Clamp01(t);

            entra.volume = Mathf.Lerp(volumenEntraInicial, volumenEntra, k);

            if (sale != null)
            {
                sale.volume = Mathf.Lerp(volumenSaleInicial, 0f, k);
            }

            yield return null;
        }

        entra.volume = volumenEntra;

        if (sale != null)
        {
            sale.volume = 0f;
            sale.Stop();
        }

        fundidoMusica = null;
    }
}
