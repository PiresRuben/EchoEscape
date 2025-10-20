using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class EchoPlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 7f;
    public float gravity = -20f;
    public Transform cameraTransform;

    [Header("Echo Intensities")]
    public float stepIntensity = 0.6f;
    public float landIntensity = 1.2f;
    public float interactIntensity = 0.8f;

    [Header("Footstep Echo Throttling")]
    public float stepMinDistance = 3.0f;
    public float stepMinInterval = 0.45f;
    public float stepMinSpeed = 1.5f;

    [Header("Interaction")]
    public float interactRange = 3.0f;
    public float interactRadius = 0.25f;
    public LayerMask interactMask;

    [Header("Look")]
    public float mouseSensitivity = 1.0f;
    public float lookSpeed = 100f;

    [Header("Walk Mode")]
    public float walkSpeed = 3f;
    public bool walkToggleMode = false;
    public InputActionReference walkActionRef;

    private bool isWalking = false;
    private InputAction walkAction => walkActionRef?.action;



    float yaw;
    float pitch;

    CharacterController cc;
    Vector2 moveInput;
    Vector3 velocity;
    bool jumpPressed;
    bool wasGrounded;
    Vector3 lastStepPos;
    float lastStepTime;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        lastStepPos = transform.position;

        if (!cameraTransform && Camera.main)
            cameraTransform = Camera.main.transform;

        if (walkAction != null)
            walkAction.Enable();

        yaw = transform.eulerAngles.y;
        if (cameraTransform)
        {
            pitch = cameraTransform.localEulerAngles.x;
            if (pitch > 180f) pitch -= 360f;
        }
    }

    void OnMove(InputValue v) => moveInput = v.Get<Vector2>();
    void OnJump(InputValue v) { if (v.isPressed) jumpPressed = true; }
    void OnInteract(InputValue v)
    {
        if (!v.isPressed) return;

        Vector3 origin = cameraTransform ? cameraTransform.position : transform.position + Vector3.up * 1.6f;
        Vector3 dir = cameraTransform ? cameraTransform.forward : transform.forward;

        if (Physics.SphereCast(origin, interactRadius, dir, out RaycastHit hit, interactRange, interactMask, QueryTriggerInteraction.Ignore))
        {
            var interactable = hit.collider.GetComponentInParent<IInteractable>();
            if (interactable != null)
            {
                interactable.Interact(this);
                EchoWaveManager.Instance?.EmitDefaultWave(hit.point, interactIntensity);
            }
        }
    }

    void Update()
    {
        float speed = isWalking ? walkSpeed : moveSpeed;
        Vector3 move = (transform.right * moveInput.x + transform.forward * moveInput.y) * speed;

        if (walkAction != null)
        {
            if (walkToggleMode)
            {
                if (walkAction.triggered) isWalking = !isWalking;
            }
            else
            {
                isWalking = walkAction.ReadValue<float>() > 0.5f;
            }
        }

        if (cc.isGrounded)
        {
            velocity.y = -1f;
            if (jumpPressed)
            {
                velocity.y = jumpForce;
                jumpPressed = false;
            }
        }
        else
        {
            velocity.y += gravity * Time.deltaTime;
        }

        Vector3 motion = move + new Vector3(0, velocity.y, 0);
        cc.Move(motion * Time.deltaTime);

        if (!wasGrounded && cc.isGrounded)
        {
            EchoWaveManager.Instance?.EmitDefaultWave(transform.position, landIntensity);
            lastStepTime = Time.time;
            lastStepPos = transform.position;
        }

        if (cc.isGrounded && !isWalking)
        {
            float horizSpeed = new Vector3(cc.velocity.x, 0f, cc.velocity.z).magnitude;
            float dist = Vector3.Distance(transform.position, lastStepPos);

            if (horizSpeed >= stepMinSpeed &&
                dist >= stepMinDistance &&
                Time.time - lastStepTime >= stepMinInterval)
            {
                EchoWaveManager.Instance?.EmitDefaultWave(transform.position, stepIntensity, EchoWaveManager.EchoWaveKind.Gameplay);
                lastStepPos = transform.position;
                lastStepTime = Time.time;
            }
        }



        wasGrounded = cc.isGrounded;
    }

    void LateUpdate()
    {
        LookAround();
    }

    void LookAround()
    {
        if (!cameraTransform) return;
        if (Cursor.lockState != CursorLockMode.Locked) return;

        Vector2 md = Mouse.current != null ? Mouse.current.delta.ReadValue() : Vector2.zero;

        float scale = mouseSensitivity * lookSpeed * Time.unscaledDeltaTime;
        yaw += md.x * scale;
        pitch -= md.y * scale;
        pitch = Mathf.Clamp(pitch, -80f, 80f);

        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    public void SetSensitivity(float value)
    {
        mouseSensitivity = value;
    }
}
