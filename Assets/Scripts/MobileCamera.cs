
using UnityEngine;

public class MobileCamera : MonoBehaviour
{
    [Header("Camera")]
    public Transform player;
    public float sensitivity = 0.15f;
    public float smoothness = 12f;

    [Header("Touch Area")]
    [Range(0.3f, 0.8f)]
    public float touchStartX = 0.4f;

    [Header("Vertical Limits")]
    public float minAngle = -75f;
    public float maxAngle = 75f;

    private float rotationX;
    private float rotationY;
    private int activeTouchId = -1;

    void Start()
    {
        if (player == null)
            player = transform.parent;

        Vector3 angles = transform.localEulerAngles;

        rotationX = NormalizeAngle(angles.x);

        rotationY = player != null
            ? player.eulerAngles.y
            : angles.y;
    }

    void Update()
    {
        Vector2 input = Vector2.zero;

        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);

                if (touch.phase == TouchPhase.Began &&
                    touch.position.x > Screen.width * touchStartX)
                {
                    if (activeTouchId == -1)
                        activeTouchId = touch.fingerId;
                }

                if (touch.fingerId == activeTouchId)
                {
                    if (touch.phase == TouchPhase.Moved)
                        input = touch.deltaPosition;

                    if (touch.phase == TouchPhase.Ended ||
                        touch.phase == TouchPhase.Canceled)
                    {
                        activeTouchId = -1;
                    }

                    break;
                }
            }
        }
        else
        {
            activeTouchId = -1;

            input = new Vector2(
                Input.GetAxis("Mouse X") * 10f,
                Input.GetAxis("Mouse Y") * 10f
            );
        }

        rotationY += input.x * sensitivity;
        rotationX -= input.y * sensitivity;

        rotationX = Mathf.Clamp(
            rotationX,
            minAngle,
            maxAngle
        );

        if (player != null)
        {
            Quaternion targetRotation =
                Quaternion.Euler(0f, rotationY, 0f);

            player.rotation = Quaternion.Slerp(
                player.rotation,
                targetRotation,
                smoothness * Time.deltaTime
            );
        }

        Quaternion cameraRotation =
            Quaternion.Euler(rotationX, 0f, 0f);

        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            cameraRotation,
            smoothness * Time.deltaTime
        );
    }

    float NormalizeAngle(float angle)
    {
        if (angle > 180f)
            angle -= 360f;

        return angle;
    }
}
