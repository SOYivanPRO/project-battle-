using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(MobileControlsUI))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5.5f;
    public float gravity = -20f;
    public float jumpHeight = 1.2f;
    public Transform cameraTransform;
    public float lookSensitivity = 2f;

    private CharacterController controller;
    private Vector2 moveInput;
    private Vector2 lookInput;
    private float verticalVelocity;
    private float yaw;
    private float pitch = 15f;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        yaw = transform.eulerAngles.y;
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        lookInput = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
        if (Input.GetMouseButtonDown(0)) Attack();
        if (Input.GetButtonDown("Jump")) Jump();
#endif
        Move();
        AimCamera();
    }

    public void SetMoveInput(Vector2 input) => moveInput = Vector2.ClampMagnitude(input, 1f);

    // Acumula el movimiento del dedo hasta el siguiente fotograma.
    public void SetLookInput(Vector2 input) => lookInput += input;

    public void Jump()
    {
        if (controller.isGrounded)
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }

    private void Move()
    {
        if (controller.isGrounded && verticalVelocity < 0) verticalVelocity = -2f;
        Vector3 forward = cameraTransform ? cameraTransform.forward : transform.forward;
        Vector3 right = cameraTransform ? cameraTransform.right : transform.right;
        forward.y = 0; right.y = 0;
        forward.Normalize(); right.Normalize();

        Vector3 direction = forward * moveInput.y + right * moveInput.x;
        if (direction.sqrMagnitude > 1f) direction.Normalize();
        controller.Move(direction * moveSpeed * Time.deltaTime);
        verticalVelocity += gravity * Time.deltaTime;
        controller.Move(Vector3.up * verticalVelocity * Time.deltaTime);

        if (direction.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(direction), 12f * Time.deltaTime);
    }

    private void AimCamera()
    {
        if (!cameraTransform) { lookInput = Vector2.zero; return; }
        yaw += lookInput.x * lookSensitivity;
        pitch = Mathf.Clamp(pitch - lookInput.y * lookSensitivity, -25f, 65f);
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 target = transform.position + Vector3.up * 1.5f;
        cameraTransform.position = target + rotation * new Vector3(0, 1.2f, -4.5f);
        cameraTransform.rotation = rotation;
        lookInput = Vector2.zero;
    }

    public void Attack()
    {
        if (!cameraTransform) return;
        GameObject orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        orb.name = "EnergyProjectile";
        orb.transform.position = cameraTransform.position + cameraTransform.forward * 0.8f;
        orb.transform.localScale = Vector3.one * 0.25f;
        Destroy(orb.GetComponent<Collider>());
        Rigidbody body = orb.AddComponent<Rigidbody>();
        body.useGravity = false;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.velocity = cameraTransform.forward * 18f;
        orb.AddComponent<EnergyProjectile>();
        Destroy(orb, 4f);
    }
}