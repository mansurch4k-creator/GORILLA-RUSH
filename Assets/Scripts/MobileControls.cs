using UnityEngine;

public class MobileControls : MonoBehaviour
{
    public static MobileControls Instance { get; private set; }

    public Vector2 MoveInput { get; private set; }
    public bool JumpPressed { get; private set; }

    private Vector2 touchStart;
    private int joystickFinger = -1;

    [Header("Settings")]
    public float joystickRadius = 100f;
    public float jumpAreaStart = 0.8f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Update()
    {
        JumpPressed = false;

        if (Input.touchCount == 0)
        {
            joystickFinger = -1;
            MoveInput = Vector2.zero;
            return;
        }

        foreach (Touch touch in Input.touches)
        {
            if (touch.fingerId == joystickFinger)
            {
                if (touch.phase == TouchPhase.Moved ||
                    touch.phase == TouchPhase.Stationary)
                {
                    MoveInput = Vector2.ClampMagnitude(
                        (touch.position - touchStart) / joystickRadius,
                        1f
                    );
                }

                if (touch.phase == TouchPhase.Ended ||
                    touch.phase == TouchPhase.Canceled)
                {
                    joystickFinger = -1;
                    MoveInput = Vector2.zero;
                }

                continue;
            }

            if (touch.phase != TouchPhase.Began)
                continue;

            if (touch.position.x < Screen.width * 0.5f &&
                joystickFinger == -1)
            {
                joystickFinger = touch.fingerId;
                touchStart = touch.position;
            }
            else if (touch.position.x > Screen.width * jumpAreaStart)
            {
                JumpPressed = true;
            }
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
