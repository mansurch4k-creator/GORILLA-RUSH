
using UnityEngine;

public class GorillaAnimation : MonoBehaviour
{
    [Header("Body")]
    public Transform body;
    public float bodyBobAmount = 0.06f;
    public float animationSpeed = 6f;

    [Header("Arms")]
    public Transform leftArm;
    public Transform rightArm;
    public float armSwing = 22f;

    [Header("Animation")]
    public float smoothness = 8f;

    private Vector3 bodyStart;
    private Quaternion leftStart;
    private Quaternion rightStart;

    void Start()
    {
        if (body != null)
            bodyStart = body.localPosition;

        if (leftArm != null)
            leftStart = leftArm.localRotation;

        if (rightArm != null)
            rightStart = rightArm.localRotation;
    }

    void Update()
    {
        Vector2 input = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );

        if (MobileControls.Instance != null)
            input += MobileControls.Instance.MoveInput;

        float movement = Mathf.Clamp01(input.magnitude);
        float wave = Mathf.Sin(Time.time * animationSpeed);

        if (body != null)
        {
            Vector3 target = bodyStart +
                Vector3.up * wave * bodyBobAmount * movement;

            body.localPosition = Vector3.Lerp(
                body.localPosition,
                target,
                smoothness * Time.deltaTime
            );
        }

        if (leftArm != null)
        {
            Quaternion target = leftStart *
                Quaternion.Euler(
                    wave * armSwing * movement, 0, 0
                );

            leftArm.localRotation = Quaternion.Slerp(
                leftArm.localRotation,
                target,
                smoothness * Time.deltaTime
            );
        }

        if (rightArm != null)
        {
            Quaternion target = rightStart *
                Quaternion.Euler(
                    -wave * armSwing * movement, 0, 0
                );

            rightArm.localRotation = Quaternion.Slerp(
                rightArm.localRotation,
                target,
                smoothness * Time.deltaTime
            );
        }
    }
}
