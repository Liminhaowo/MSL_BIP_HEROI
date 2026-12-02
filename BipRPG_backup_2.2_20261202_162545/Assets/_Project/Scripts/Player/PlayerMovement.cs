using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movimento")]
    public float speed = 5f;
    public float jumpHeight = 1.2f;
    public float gravity = -20f;
    public Transform cam;
    public Animator animator;

    private CharacterController controller;
    private Health health;
    private Vector3 verticalVelocity;
    private InputAction moveAction;
    private InputAction jumpAction;
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private BipCamera orbitCamera;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        health = GetComponent<Health>();

        if (cam == null)
            cam = Camera.main != null ? Camera.main.transform : null;

        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
    }

    private void Start()
    {
        if (Camera.main == null)
            return;
        orbitCamera = Camera.main.GetComponent<BipCamera>();
        if (orbitCamera == null)
            orbitCamera = Camera.main.gameObject.AddComponent<BipCamera>();
        if (orbitCamera.target == null)
            orbitCamera.target = transform;
        cam = orbitCamera.transform;
    }

    private void Update()
    {
        bool alive = health == null || health.Current > 0;
        Vector2 input = alive && moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        Vector3 horizontal = Vector3.zero;

        if (cam != null)
        {
            Vector3 forward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
            Vector3 right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
            horizontal = forward * input.y + right * input.x;
        }
        else
        {
            horizontal = new Vector3(input.x, 0f, input.y);
        }

        if (horizontal.sqrMagnitude > 1f)
            horizontal.Normalize();

        controller.Move((horizontal * speed + verticalVelocity) * Time.deltaTime);

        Vector3 facing = orbitCamera != null && orbitCamera.IsAiming
            ? Vector3.ProjectOnPlane(cam.forward, Vector3.up)
            : horizontal;
        if (facing.sqrMagnitude > 0.0001f)
        {
            Quaternion target = Quaternion.LookRotation(facing);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                target,
                720f * Time.deltaTime);
        }

        if (controller.isGrounded)
        {
            if (verticalVelocity.y < 0f)
                verticalVelocity.y = -2f;

            if (alive && jumpAction != null && jumpAction.WasPressedThisFrame())
                verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        verticalVelocity.y += gravity * Time.deltaTime;

        if (animator != null)
        {
            float speedValue = horizontal.sqrMagnitude > 0.0001f ? 1f : 0f;
            float current = animator.GetFloat(SpeedHash);
            animator.SetFloat(SpeedHash, Mathf.MoveTowards(current, speedValue, 5f * Time.deltaTime));
        }
    }
}
