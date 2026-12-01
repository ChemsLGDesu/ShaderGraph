using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Controlador de cápsula caminante para la escena de la bahía.
/// Usa CharacterController para colisionar con terreno, muelles y la superficie del agua.
/// Todo el input se gestiona con UnityEngine.InputSystem mediante un InputActionMap propio.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(CharacterController))]
public class CapsuleWalkerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float walkSpeed = 4.0f;
    public float sprintMultiplier = 1.8f;
    public float jumpHeight = 1.1f;
    public float gravity = -18.0f;

    [Header("Agua")]
    public float waterDrag = 0.75f;
    public float waterSurfaceY = 0.0f;
    [Tooltip("Altura de la raíz de la cápsula al flotar. Negativo = parte sumergida.")]
    public float waterFloatDepth = -1.0f;
    public float waterSinkSpeed = 2.5f;
    public float waterBobAmplitude = 0.04f;
    public float waterBobFrequency = 2.5f;

    [Header("Visual de la cápsula")]
    public Transform capsuleVisual;
    public float visualTurnSpeed = 12.0f;

    [Header("Cámara")]
    public Transform cameraTransform;
    public float mouseSensitivity = 0.12f;
    public float minPitch = -70.0f;
    public float maxPitch = 80.0f;
    public float thirdPersonDistance = 6.0f;
    public float thirdPersonHeight = 1.4f;
    public float firstPersonEyeHeight = 1.65f;
    public float initialYaw = 90.0f;
    public float initialPitch = 18.0f;
    public bool firstPerson = false;

    CharacterController controller;
    InputActionMap actionMap;
    InputAction moveAction;
    InputAction sprintAction;
    InputAction jumpAction;
    InputAction lookAction;
    InputAction orbitAction;
    InputAction toggleViewAction;
    InputAction escapeAction;
    InputAction lockAction;

    Vector2 moveInput;
    bool sprintHeld;
    bool jumpRequested;
    bool orbitHeld;
    float yaw;
    float pitch;
    float verticalVelocity;
    float visualBaseY = 1.0f;
    float currentBob;
    bool isOnWater;
    float lookEnableTime;
    Vector3 lastMoveDirection = Vector3.forward;

    void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (capsuleVisual == null)
            capsuleVisual = transform.Find("CapsuleVisual");

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        if (capsuleVisual != null)
            visualBaseY = capsuleVisual.localPosition.y;

        yaw = initialYaw;
        pitch = initialPitch;

        BuildInputActions();
        UpdateCameraTransform();
    }

    void OnEnable()
    {
        actionMap?.Enable();
        lookEnableTime = Time.time + 0.5f;
        LockCursor();
    }

    void OnDisable()
    {
        actionMap?.Disable();
        UnlockCursor();
    }

    void BuildInputActions()
    {
        actionMap = new InputActionMap("PlayerCapsule");

        moveAction = actionMap.AddAction("Move", InputActionType.Value, expectedControlLayout: "Vector2");
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");

        sprintAction = actionMap.AddAction("Sprint", InputActionType.Button, "<Keyboard>/leftShift");
        jumpAction = actionMap.AddAction("Jump", InputActionType.Button, "<Keyboard>/space");
        lookAction = actionMap.AddAction("Look", InputActionType.Value, "<Mouse>/delta", expectedControlLayout: "Vector2");
        orbitAction = actionMap.AddAction("Orbit", InputActionType.Button, "<Mouse>/rightButton");
        toggleViewAction = actionMap.AddAction("ToggleView", InputActionType.Button, "<Keyboard>/v");
        escapeAction = actionMap.AddAction("Escape", InputActionType.Button, "<Keyboard>/escape");
        lockAction = actionMap.AddAction("LockCursor", InputActionType.Button, "<Mouse>/leftButton");

        sprintAction.performed += _ => sprintHeld = true;
        sprintAction.canceled += _ => sprintHeld = false;
        jumpAction.performed += _ => jumpRequested = true;
        orbitAction.performed += _ => orbitHeld = true;
        orbitAction.canceled += _ => orbitHeld = false;
        toggleViewAction.performed += _ => ToggleView();
        escapeAction.performed += _ => UnlockCursor();
        lockAction.performed += _ => LockCursor();
    }

    void Update()
    {
        UpdateWaterState();
        UpdateLook();
        UpdateMovement();
        UpdateVisual();
        UpdateCameraTransform();
    }

    void UpdateWaterState()
    {
        isOnWater = transform.position.y <= waterSurfaceY + 0.05f;
    }

    void UpdateLook()
    {
        if (Time.time < lookEnableTime) return;

        bool canLook = Cursor.lockState == CursorLockMode.Locked || orbitHeld;
        if (!canLook) return;

        Vector2 delta = lookAction.ReadValue<Vector2>();
        // Ignora el salto brusco que produce el bloqueo del cursor.
        if (delta.sqrMagnitude > 2500.0f) return;
        delta = Vector2.ClampMagnitude(delta, 100.0f);
        yaw += delta.x * mouseSensitivity;
        pitch -= delta.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
    }

    void UpdateMovement()
    {
        moveInput = moveAction.ReadValue<Vector2>();

        Quaternion yawRotation = Quaternion.Euler(0.0f, yaw, 0.0f);
        Vector3 direction = yawRotation * new Vector3(moveInput.x, 0.0f, moveInput.y);

        if (direction.sqrMagnitude > 1.0f)
            direction.Normalize();

        if (direction.sqrMagnitude > 0.0001f)
            lastMoveDirection = direction;

        float speed = walkSpeed * (sprintHeld ? sprintMultiplier : 1.0f);
        if (isOnWater)
            speed *= 1.0f - waterDrag * 0.5f;

        Vector3 motion = direction * speed * Time.deltaTime;

        if (isOnWater)
        {
            // Flotación: la cápsula se hunde parcialmente hasta waterFloatDepth
            // y se mantiene ahí con un pequeño vaivén visual.
            float targetY = waterSurfaceY + waterFloatDepth;
            float deltaY = Mathf.Clamp(
                targetY - transform.position.y,
                -waterSinkSpeed * Time.deltaTime,
                waterSinkSpeed * Time.deltaTime);

            motion += Vector3.up * deltaY;
            verticalVelocity = 0.0f;
            jumpRequested = false;
        }
        else
        {
            if (controller.isGrounded && verticalVelocity < 0.0f)
                verticalVelocity = -2.0f;

            if (controller.isGrounded && jumpRequested)
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2.0f * gravity);

            jumpRequested = false;
            verticalVelocity += gravity * Time.deltaTime;
            motion += Vector3.up * verticalVelocity * Time.deltaTime;
        }

        controller.Move(motion);
    }

    void UpdateVisual()
    {
        float targetBob = isOnWater
            ? Mathf.Sin(Time.time * waterBobFrequency) * waterBobAmplitude
            : 0.0f;

        currentBob = Mathf.Lerp(currentBob, targetBob, 10.0f * Time.deltaTime);

        if (capsuleVisual == null) return;

        Vector3 local = capsuleVisual.localPosition;
        local.y = visualBaseY + currentBob;
        capsuleVisual.localPosition = local;

        Vector3 flat = new Vector3(lastMoveDirection.x, 0.0f, lastMoveDirection.z);
        if (flat.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(flat.normalized, Vector3.up);
            capsuleVisual.rotation = Quaternion.Slerp(
                capsuleVisual.rotation, targetRotation, visualTurnSpeed * Time.deltaTime);
        }
    }

    void UpdateCameraTransform()
    {
        if (cameraTransform == null) return;

        Quaternion orbitRotation = Quaternion.Euler(pitch, yaw, 0.0f);

        if (firstPerson)
        {
            cameraTransform.localPosition = new Vector3(0.0f, firstPersonEyeHeight + currentBob, 0.0f);
            cameraTransform.localRotation = orbitRotation;
            return;
        }

        Vector3 target = new Vector3(0.0f, thirdPersonHeight + currentBob, 0.0f);
        Vector3 desired = target - orbitRotation * Vector3.forward * thirdPersonDistance;

        // Evita que la cámara entre en terreno, rocas o muelle.
        Vector3 targetWorld = transform.TransformPoint(target);
        Vector3 desiredWorld = transform.TransformPoint(desired);
        Vector3 ray = desiredWorld - targetWorld;
        float distance = ray.magnitude;
        if (distance > 0.01f)
        {
            int mask = ~(1 << 2); // excluye la capa Ignore Raycast del jugador
            RaycastHit hit;
            if (Physics.SphereCast(targetWorld, 0.3f, ray.normalized, out hit, distance,
                    mask, QueryTriggerInteraction.Ignore))
            {
                float safeDistance = Mathf.Max(0.6f, hit.distance - 0.1f);
                desiredWorld = targetWorld + ray.normalized * safeDistance;
                desired = transform.InverseTransformPoint(desiredWorld);
            }
        }

        cameraTransform.localPosition = desired;
        cameraTransform.localRotation = Quaternion.LookRotation(target - desired, Vector3.up);
    }

    public void ResetView(float newYaw, float newPitch)
    {
        yaw = newYaw;
        pitch = Mathf.Clamp(newPitch, minPitch, maxPitch);
        lookEnableTime = Time.time + 0.5f;
        UpdateCameraTransform();
    }

    void ToggleView()
    {
        firstPerson = !firstPerson;
        if (capsuleVisual != null)
            capsuleVisual.gameObject.SetActive(!firstPerson);
    }

    static void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    static void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
