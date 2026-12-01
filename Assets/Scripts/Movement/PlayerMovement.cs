using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    public static PlayerMovement inst;

    [Header("Movement")]
    [SerializeField, Min(0f)] private float movementSpeed = 4f;
    [SerializeField] private KeyGer keyInput;
    [SerializeField] private Rigidbody body;

    [Header("Camera")]
    [SerializeField] public Camera playerCamera;
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private float mouseSensitivity = 180f;
    [SerializeField] private float minPitch = -80f;
    [SerializeField] private float maxPitch = 80f;
    [SerializeField] private bool lockCursor = true;
    [SerializeField] private AudioSource aus;
    public GameObject lightner;
    public IInteractable currItem;
    public bool IsWalking => moveInput.sqrMagnitude > 0.001f;
    
    private Vector2 moveInput;
    private float cameraYaw;
    private float cameraPitch;

    private void Awake()
    {
        inst = this;

        if (body == null)
            body = GetComponent<Rigidbody>();

        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.constraints |= RigidbodyConstraints.FreezeRotation;

        if (playerCamera == null)
            playerCamera = Camera.main;

        if (cameraPivot == null && playerCamera != null)
            cameraPivot = playerCamera.transform.parent;

        if (cameraPivot != null)
            cameraPitch = NormalizeAngle(cameraPivot.localEulerAngles.x);

        if (keyInput == null)
            keyInput = FindObjectOfType<KeyGer>();

       
    }
    public void startgame()
    {
        if (lockCursor)
            SetCursorLocked(true);
    }
    private void OnEnable()
    {
        if (keyInput == null)
            keyInput = FindObjectOfType<KeyGer>();

        if (keyInput != null)
        {
            keyInput.MovePressed += OnMovePressed;
            keyInput.MoveReleased += OnMoveReleased;
        }
    }

    private void OnDisable()
    {
        if (keyInput != null)
        {
            keyInput.MovePressed -= OnMovePressed;
            keyInput.MoveReleased -= OnMoveReleased;
        }
    }

    private void Update()
    {
        RotateCamera();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void OnMovePressed(Vector2 direction)
    {
        moveInput += direction;
        if (aus != null)
            aus.Play();
    }

    private void OnMoveReleased(Vector2 direction)
    {
        moveInput -= direction;
        moveInput.x = Mathf.Clamp(moveInput.x, -1f, 1f);
        moveInput.y = Mathf.Clamp(moveInput.y, -1f, 1f);
        if (moveInput == Vector2.zero && aus != null)
            aus.Stop();
    }

    private void Move()
    {
        Vector3 forward = playerCamera != null ? playerCamera.transform.forward : transform.forward;
        Vector3 right = playerCamera != null ? playerCamera.transform.right : transform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 movement = right * moveInput.x + forward * moveInput.y;
        if (movement.sqrMagnitude > 1f)
            movement.Normalize();

        Vector3 velocity = movement * movementSpeed;
        velocity.y = body.linearVelocity.y;
        body.linearVelocity = velocity;
    }

    private void RotateCamera()
    {
        if (cameraPivot == null)
            return;

        float yaw = Input.GetAxisRaw("Mouse X") * mouseSensitivity * Time.deltaTime;
        float pitch = Input.GetAxisRaw("Mouse Y") * mouseSensitivity * Time.deltaTime;

        cameraYaw += yaw;
        cameraPitch = Mathf.Clamp(cameraPitch - pitch, minPitch, maxPitch);
        cameraPivot.localRotation = Quaternion.Euler(cameraPitch, cameraYaw, 0f);

       // if (lockCursor && Input.GetKeyDown(KeyCode.Escape))
            //SetCursorLocked(false);
        //else if (lockCursor && Input.GetMouseButtonDown(0))
            //SetCursorLocked(true);
    }

    private void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    private static float NormalizeAngle(float angle)
    {
        angle %= 360f;
        return angle > 180f ? angle - 360f : angle;
    }
}
