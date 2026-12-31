
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MobileGameUI : MonoBehaviour
{
    public GorillaRushController player;

    private Canvas canvas;

    void Start()
    {
        if (player == null)
        {
            player = FindObjectOfType<GorillaRushController>();
        }

        CreateInterface();
    }

    void CreateInterface()
    {
        GameObject canvasObject = new GameObject("Mobile UI");

        canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();

        CreateJoystick(canvas.transform);
        CreateJumpButton(canvas.transform);

        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject events = new GameObject("EventSystem");
            events.AddComponent<EventSystem>();
            events.AddComponent<StandaloneInputModule>();
        }
    }

    void CreateJoystick(Transform parent)
    {
        GameObject baseObject = CreateImage(
            "Joystick",
            parent,
            new Vector2(0, 0),
            new Vector2(170, 170)
        );

        RectTransform joystick = baseObject.GetComponent<RectTransform>();

        joystick.anchorMin = Vector2.zero;
        joystick.anchorMax = Vector2.zero;
        joystick.anchoredPosition = new Vector2(150, 150);

        Image baseImage = baseObject.GetComponent<Image>();
        baseImage.color = new Color(0.05f, 0.05f, 0.05f, 0.55f);
        baseImage.raycastTarget = true;

        GameObject knobObject = CreateImage(
            "Joystick Knob",
            baseObject.transform,
            new Vector2(0.5f, 0.5f),
            new Vector2(70, 70)
        );

        RectTransform knob = knobObject.GetComponent<RectTransform>();
        knob.anchoredPosition = Vector2.zero;

        Image knobImage = knobObject.GetComponent<Image>();
        knobImage.color = new Color(1f, 0.15f, 0.15f, 0.9f);

        // Knob не должен перехватывать касания джойстика.
        knobImage.raycastTarget = false;

        JoystickTouch touch = baseObject.AddComponent<JoystickTouch>();
        touch.controller = player;
        touch.knob = knob;
    }

    void CreateJumpButton(Transform parent)
    {
        GameObject buttonObject = CreateImage(
            "Jump Button",
            parent,
            new Vector2(1, 0),
            new Vector2(130, 130)
        );

        RectTransform rect = buttonObject.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(1, 0);
        rect.anchorMax = new Vector2(1, 0);
        rect.anchoredPosition = new Vector2(-150, 150);

        Image buttonImage = buttonObject.GetComponent<Image>();
        buttonImage.color = new Color(0.9f, 0.08f, 0.08f, 0.85f);

        Button button = buttonObject.AddComponent<Button>();

        button.onClick.AddListener(() =>
        {
            if (player != null)
            {
                player.RequestMobileJump();
            }
        });

        GameObject label = new GameObject("Jump Label");
        label.transform.SetParent(buttonObject.transform, false);

        Text text = label.AddComponent<Text>();
        text.text = "JUMP";
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.fontSize = 28;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.raycastTarget = false;

        RectTransform labelRect = label.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
    }

    GameObject CreateImage(
        string objectName,
        Transform parent,
        Vector2 anchor,
        Vector2 size
    )
    {
        GameObject obj = new GameObject(objectName);
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.AddComponent<RectTransform>();

        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.sizeDelta = size;

        obj.AddComponent<Image>();

        return obj;
    }
}

public class JoystickTouch : MonoBehaviour,
    IPointerDownHandler,
    IDragHandler,
    IPointerUpHandler
{
    public GorillaRushController controller;
    public RectTransform knob;

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        RectTransform rect = GetComponent<RectTransform>();

        Vector2 localPoint;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rect,
            eventData.position,
            eventData.pressEventCamera,
            out localPoint))
        {
            Vector2 input = Vector2.ClampMagnitude(
                localPoint / (rect.sizeDelta.x * 0.5f),
                1f
            );

            if (knob != null)
            {
                knob.anchoredPosition = input * 45f;
            }

            if (controller != null)
            {
                controller.SetMobileInput(input);
            }
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (knob != null)
        {
            knob.anchoredPosition = Vector2.zero;
        }

        if (controller != null)
        {
            controller.SetMobileInput(Vector2.zero);
        }
    }
}
