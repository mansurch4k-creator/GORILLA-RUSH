using UnityEngine;

public class MobileControls : MonoBehaviour
{
    public static MobileControls Instance;

    public Vector2 MoveInput { get; private set; }
    public bool JumpPressed { get; private set; }

    private Vector2 touchStart;
    private int joystickFinger = -1;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        JumpPressed = false;

        foreach (Touch touch in Input.touches)
        {
            if (touch.position.x < Screen.width * 0.5f)
            {
                if (touch.phase == TouchPhase.Began &&
                    joystickFinger == -1)
                {
                    joystickFinger = touch.fingerId;
                    touchStart = touch.position;
                }

                if (touch.fingerId == joystickFinger)
                {
                    MoveInput = Vector2.ClampMagnitude(
                        (touch.position - touchStart) / 100f, 1f);

                    if (touch.phase == TouchPhase.Ended ||
                        touch.phase == TouchPhase.Canceled)
                    {
                        joystickFinger = -1;
                        MoveInput = Vector2.zero;
                    }
                }
            }
            else if (touch.position.x > Screen.width * 0.8f &&
                     touch.phase == TouchPhase.Began)
            {
                JumpPressed = true;
            }
        }
    }
}
