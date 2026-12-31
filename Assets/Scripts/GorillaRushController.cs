
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GorillaRushController : MonoBehaviour
{
    [Header("Hands")]
    public Transform leftHand;
    public Transform rightHand;
    public float pushStrength = 7.5f;

    [Header("Movement")]
    public float maxSpeed = 8f;
    public float moveForce = 28f;
    public float jumpForce = 5.5f;

    [Header("Mobile")]
    public Vector2 mobileMoveInput;
    public Transform movementCamera;

    [Header("Ground")]
    public float groundCheckDistance = 1.2f;
    public LayerMask groundLayers = ~0;

    private Rigidbody rb;
    private Vector3 lastLeft;
    private Vector3 lastRight;
    private bool mobileJumpRequested;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }

    void Start()
    {
        if (leftHand != null)
            lastLeft = leftHand.position;

        if (rightHand != null)
            lastRight = rightHand.position;

        if (movementCamera == null && Camera.main != null)
            movementCamera = Camera.main.transform;
    }

    public void SetMobileInput(Vector2 input)
    {
        mobileMoveInput = Vector2.ClampMagnitude(input, 1f);
    }

    public void RequestMobileJump()
    {
        mobileJumpRequested = true;
    }

    void FixedUpdate()
    {
        if (leftHand != null)
            MoveHand(leftHand, ref lastLeft);

        if (rightHand != null)
            MoveHand(rightHand, ref lastRight);

        DesktopAndMobileMovement();
        LimitSpeed();
    }

    void MoveHand(Transform hand, ref Vector3 previous)
    {
        Vector3 movement = hand.position - previous;

        if (movement.sqrMagnitude > 0.0001f)
        {
            if (Physics.SphereCast(
                previous,
                0.12f,
                movement.normalized,
                out RaycastHit hit,
                movement.magnitude + 0.08f,
                groundLayers,
                QueryTriggerInteraction.Ignore))
            {
                Vector3 force =
                    -movement.normalized * pushStrength;

                force = Vector3.ProjectOnPlane(force, hit.normal);

                rb.AddForce(force, ForceMode.VelocityChange);
            }
        }

        previous = hand.position;
    }

    void DesktopAndMobileMovement()
    {
        float x = Mathf.Clamp(
            Input.GetAxisRaw("Horizontal") + mobileMoveInput.x,
            -1f, 1f);

        float z = Mathf.Clamp(
            Input.GetAxisRaw("Vertical") + mobileMoveInput.y,
            -1f, 1f);

        Transform cam = movementCamera != null
            ? movementCamera
            : transform;

        Vector3 forward = cam.forward;
        Vector3 right = cam.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 direction = right * x + forward * z;

        if (direction.sqrMagnitude > 1f)
            direction.Normalize();

        rb.AddForce(
            direction * moveForce,
            ForceMode.Acceleration);

        if (mobileJumpRequested || Input.GetKey(KeyCode.Space))
        {
            if (IsGrounded())
            {
                rb.AddForce(
                    Vector3.up * jumpForce,
                    ForceMode.VelocityChange);
            }

            mobileJumpRequested = false;
        }
    }

    bool IsGrounded()
    {
        Vector3 origin =
            transform.position + Vector3.up * 0.1f;

        return Physics.Raycast(
            origin,
            Vector3.down,
            groundCheckDistance,
            groundLayers,
            QueryTriggerInteraction.Ignore);
    }

    void LimitSpeed()
    {
        Vector3 horizontal = new Vector3(
            rb.velocity.x,
            0f,
            rb.velocity.z);

        if (horizontal.magnitude > maxSpeed)
        {
            horizontal = horizontal.normalized * maxSpeed;

            rb.velocity = new Vector3(
                horizontal.x,
                rb.velocity.y,
                horizontal.z);
        }
    }
}
