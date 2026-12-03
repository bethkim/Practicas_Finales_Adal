using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Movimiento en primera persona con WASD, carrera con Shift izquierdo, mirada con el mouse,
/// salto con Space y encendido/apagado de la lampara con E.
/// Se espera en el objeto padre (FPPlayer), que debe tener un CharacterController.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float runSpeed = 8f;
    [SerializeField] private float jumpHeight = 1.2f;

    [Header("Camara")]
    [Tooltip("Transform de la Main Camera (hija del jugador).")]
    [SerializeField] private Transform camara;
    [SerializeField] private float mouseSensitivity = 0.2f;
    [SerializeField] private float maxPitch = 90f;

    [Header("Lampara")]
    [Tooltip("Luz de la linterna que se prende/apaga con E.")]
    [SerializeField] private Light lampara;

    [Header("Animaciones")]
    [Tooltip("Animator de Jammo (hijo del jugador). Si queda vacio se busca automaticamente.")]
    [SerializeField] private Animator animator;

    // Hashes de los parametros del AnimatorController_Jamo.
    private static readonly int BlendHash = Animator.StringToHash("Blend");
    private static readonly int JumpHash = Animator.StringToHash("Jump");

    private CharacterController characterController;
    private float velocityY;
    private float yaw;
    private float pitch;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();

        // Jammo es hijo del FPPlayer, asi que lo encontramos sin cablearlo en la escena.
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    private void Start()
    {
        // Tomamos la rotacion inicial para no dar un salto al empezar.
        yaw = transform.eulerAngles.y;

        if (camara != null)
        {
            pitch = camara.localEulerAngles.x;
        }

        BloquearCursor(true);
    }

    private void Update()
    {
        // Keyboard.current / Mouse.current pueden ser null si no hay dispositivo.
        if (Keyboard.current == null)
        {
            return;
        }

        ManejarCursor();
        MirarConMouse();
        Mover();

        // El operador ?. evita errores si la tecla se deja en None.
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            ToggleLampara();
        }
    }

    private void Mover()
    {
        // Entrada de teclado. Se normaliza para que la diagonal no sea mas rapida.
        float x = 0f;
        float z = 0f;

        if (Keyboard.current.wKey.isPressed) z += 1f;
        if (Keyboard.current.sKey.isPressed) z -= 1f;
        if (Keyboard.current.dKey.isPressed) x += 1f;
        if (Keyboard.current.aKey.isPressed) x -= 1f;

        Vector3 direccion = transform.right * x + transform.forward * z;
        direccion = Vector3.ClampMagnitude(direccion, 1f);

        // Animacion: en el Blend Tree de Jammo 0 es idle, 0.25 es caminar y 0.6 es correr.
        bool caminando = x != 0f || z != 0f;
        bool corriendo = caminando && Keyboard.current.leftShiftKey.isPressed;

        if (animator != null)
        {
            float blend = corriendo ? 0.6f : (caminando ? 0.25f : 0f);
            animator.SetFloat(BlendHash, blend);
        }

        // Gravedad y salto.
        if (characterController.isGrounded && velocityY < 0f)
        {
            velocityY = -2f; // Pequeña fuerza hacia abajo para mantenerse pegado al suelo.
        }

        if (characterController.isGrounded && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            velocityY = Mathf.Sqrt(jumpHeight * -2f * Physics.gravity.y);

            if (animator != null)
            {
                animator.SetTrigger(JumpHash);
            }
        }

        velocityY += Physics.gravity.y * Time.deltaTime;

        Vector3 movimiento = direccion * (corriendo ? runSpeed : moveSpeed);
        movimiento.y = velocityY;

        characterController.Move(movimiento * Time.deltaTime);
    }

    private void MirarConMouse()
    {
        if (camara == null || Mouse.current == null || Cursor.lockState != CursorLockMode.Locked)
        {
            return;
        }

        Vector2 delta = Mouse.current.delta.ReadValue() * mouseSensitivity;

        yaw += delta.x;
        pitch -= delta.y;
        pitch = Mathf.Clamp(pitch, -maxPitch, maxPitch);

        // El cuerpo gira en Y y la camara solo inclina en X.
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        camara.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void ManejarCursor()
    {
        // Escape libera el cursor; un clic izquierdo lo vuelve a bloquear.
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            BloquearCursor(false);
        }
        else if (!CursorLocked() && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            BloquearCursor(true);
        }
    }

    private static bool CursorLocked()
    {
        return Cursor.lockState == CursorLockMode.Locked;
    }

    private static void BloquearCursor(bool bloquear)
    {
        Cursor.lockState = bloquear ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !bloquear;
    }

    /// <summary>
    /// Enciende o apaga la lampara manteniendo el resto de la escena igual.
    /// </summary>
    public void ToggleLampara()
    {
        if (lampara != null)
        {
            lampara.enabled = !lampara.enabled;
        }
    }

    public void SetLampara(bool encendida)
    {
        if (lampara != null)
        {
            lampara.enabled = encendida;
        }
    }
}
