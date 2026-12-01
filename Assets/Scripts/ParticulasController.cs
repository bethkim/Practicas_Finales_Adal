using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Activa y desactiva los distintos efectos de particulas y el Point Light
/// con atajos de teclado. Las teclas se pueden cambiar en el Inspector.
/// </summary>
public class ParticulasController : MonoBehaviour
{
    [Header("Particulas")]
    [SerializeField] private GameObject fuego;
    [SerializeField] private GameObject chispas;
    [SerializeField] private GameObject[] niebla;

    [Header("Luz")]
    [SerializeField] private Light pointLight;

    [Header("Teclas")]
    [SerializeField] private Key teclaFuego = Key.F;
    [SerializeField] private Key teclaChispas = Key.C;
    [SerializeField] private Key teclaNiebla = Key.N;
    [SerializeField] private Key teclaLuz = Key.L;

    private void Update()
    {
        // Keyboard.current puede ser null si no hay teclado conectado.
        if (Keyboard.current == null)
        {
            return;
        }

        // El operador ?. evita errores si la tecla se deja en None.
        if (Keyboard.current[teclaFuego]?.wasPressedThisFrame == true)
        {
            ToggleFuego();
        }

        if (Keyboard.current[teclaChispas]?.wasPressedThisFrame == true)
        {
            ToggleChispas();
        }

        if (Keyboard.current[teclaNiebla]?.wasPressedThisFrame == true)
        {
            ToggleNiebla();
        }

        if (Keyboard.current[teclaLuz]?.wasPressedThisFrame == true)
        {
            ToggleLuz();
        }
    }

    public void ToggleFuego()
    {
        ToggleObjeto(fuego);
    }

    public void SetFuego(bool activo)
    {
        SetObjeto(fuego, activo);
    }

    public void ToggleChispas()
    {
        ToggleObjeto(chispas);
    }

    public void SetChispas(bool activo)
    {
        SetObjeto(chispas, activo);
    }

    /// <summary>
    /// Enciende o apaga todas las nieblas a la vez, manteniendolas sincronizadas.
    /// </summary>
    public void ToggleNiebla()
    {
        if (niebla == null || niebla.Length == 0)
        {
            return;
        }

        // Se toma el estado del primer elemento valido como referencia del grupo.
        GameObject referencia = null;
        foreach (GameObject sistema in niebla)
        {
            if (sistema != null)
            {
                referencia = sistema;
                break;
            }
        }

        if (referencia == null)
        {
            return;
        }

        SetNiebla(!referencia.activeSelf);
    }

    public void SetNiebla(bool activo)
    {
        if (niebla == null)
        {
            return;
        }

        foreach (GameObject sistema in niebla)
        {
            SetObjeto(sistema, activo);
        }
    }

    public void ToggleLuz()
    {
        if (pointLight != null)
        {
            pointLight.enabled = !pointLight.enabled;
        }
    }

    public void SetLuz(bool activa)
    {
        if (pointLight != null)
        {
            pointLight.enabled = activa;
        }
    }

    private static void ToggleObjeto(GameObject objeto)
    {
        if (objeto != null)
        {
            objeto.SetActive(!objeto.activeSelf);
        }
    }

    private static void SetObjeto(GameObject objeto, bool activo)
    {
        if (objeto != null)
        {
            objeto.SetActive(activo);
        }
    }
}
