
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GorillaRushController : MonoBehaviour
{
    public Transform leftHand;
    public Transform rightHand;

    public float pushStrength = 7.5f;
    public float maxSpeed = 8f;
    public float jumpForce = 5.5f;
    public float moveForce = 28f;

    public Vector2 mobileMoveInput;

    private Rigidbody rb;
    private Vector3 lastLeft;
    private Vector3 lastRight;
    private bool mobileJumpRequested;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void Start()
    {
        if (leftHand != null) lastLeft = leftHand.position;
        if (rightHand != null) lastRight = rightHand.position;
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
        if (leftHand != null) MoveHand(leftHand, ref lastLeft);
        if (rightHand != null) MoveHand(rightHand, ref lastRight);

        if (leftHand == null && rightHand == null)
            DesktopAndMobileMovement();

        LimitSpeed();
    }

    void MoveHand(Transform hand, ref Vector3 previous)
    {
        Vector3 movement = hand.position - previous;

        if (movement.sqrMagnitude > 0.0001f &&
            Physics.SphereCast(previous, 0.12f,
                movement.normalized, out RaycastHit hit,
                movement.magnitude + 0.08f))
        {
            Vector3 force = -movement.normalized * pushStrength;
            force = Vector3.ProjectOnPlane(force, hit.normal);
            rb.AddForce(force, ForceMode.VelocityChange);
        }

        previous = hand.position;
    }

    void DesktopAndMobileMovement()
    {
        float x = Mathf.Clamp(
            Input.GetAxisRaw("Horizontal") + mobileMoveInput.x, -1f, 1f);

        float z = Mathf.Clamp(
            Input.GetAxisRaw("Vertical") + mobileMoveInput.y, -1f, 1f);

        Vector3 direction =
            transform.right * x + transform.forward * z;

        rb.AddForce(direction.normalized * moveForce,
            ForceMode.Acceleration);

        if ((Input.GetKey(KeyCode.Space) || mobileJumpRequested)
            && IsGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce,
                ForceMode.VelocityChange);
        }

        mobileJumpRequested = false;
    }

    bool IsGrounded()
    {
        return Physics.Raycast(
            transform.position + Vector3.up * 0.1f,
            Vector3.down, 1.2f);
    }

    void LimitSpeed()
    {
        Vector3 horizontal = new Vector3(
            rb.velocity.x, 0, rb.velocity.z);

        if (horizontal.magnitude > maxSpeed)
        {
            horizontal = horizontal.normalized * maxSpeed;
            rb.velocity = new Vector3(
                horizontal.x, rb.velocity.y, horizontal.z);
        }
    }
}
