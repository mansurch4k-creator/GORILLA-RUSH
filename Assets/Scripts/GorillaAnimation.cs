
using UnityEngine;

public class GorillaAnimation : MonoBehaviour
{
    [Header("Body")]
    public Transform body;
    public float bodyBobAmount = 0.04f;
    public float animationSpeed = 5f;

    [Header("Arms")]
    public Transform leftArm;
    public Transform rightArm;
    public float armSwing = 18f;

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
        float movement = Mathf.Clamp01(
            new Vector3(
                Input.GetAxisRaw("Horizontal"),
                0,
                Input.GetAxisRaw("Vertical")
            ).magnitude
        );

        float wave = Mathf.Sin(Time.time * animationSpeed);

        if (body != null)
        {
            body.localPosition = bodyStart +
                Vector3.up * wave * bodyBobAmount * movement;
        }

        if (leftArm != null)
        {
            leftArm.localRotation = leftStart *
                Quaternion.Euler(wave * armSwing * movement, 0, 0);
        }

        if (rightArm != null)
        {
            rightArm.localRotation = rightStart *
                Quaternion.Euler(-wave * armSwing * movement, 0, 0);
        }
    }
}
