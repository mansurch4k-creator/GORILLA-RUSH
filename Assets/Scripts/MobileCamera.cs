
using UnityEngine;

public class MobileCamera : MonoBehaviour
{
    [Header("Camera")]
    public Transform player;
    public float sensitivity = 0.15f;
    public float smoothness = 12f;

    [Header("Vertical Limits")]
    public float minAngle = -75f;
    public float maxAngle = 75f;

    private float rotationX;
    private float rotationY;
    private Vector2 touchDelta;

    void Start()
    {
        if (player == null)
            player = transform.parent;

        Vector3 angles = transform.localEulerAngles;
        rotationX = angles.x;
        rotationY = player != null
            ? player.eulerAngles.y
            : angles.y;
    }

    void Update()
    {
        Vector2 input = Vector2.zero;

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.position.x > Screen.width * 0.4f)
            {
                if (touch.phase == TouchPhase.Moved)
                    input = touch.deltaPosition;
            }
        }
        else
        {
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
                Quaternion.Euler(0, rotationY, 0);

            player.rotation = Quaternion.Slerp(
                player.rotation,
                targetRotation,
                smoothness * Time.deltaTime
            );
        }

        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            Quaternion.Euler(rotationX, 0, 0),
            smoothness * Time.deltaTime
        );
    }
}
