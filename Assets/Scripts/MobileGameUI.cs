
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MobileGameUI : MonoBehaviour
{
    public GorillaRushController player;

    private RectTransform joystick;
    private RectTransform knob;
    private Vector2 joystickStart;
    private bool dragging;

    void Start()
    {
        CreateInterface();
    }

    void CreateInterface()
    {
        GameObject canvasObject = new GameObject("Mobile UI");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>();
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

        joystick = baseObject.GetComponent<RectTransform>();
        joystick.anchorMin = new Vector2(0, 0);
        joystick.anchorMax = new Vector2(0, 0);
        joystick.anchoredPosition = new Vector2(120, 120);

        Image baseImage = baseObject.GetComponent<Image>();
        baseImage.color = new Color(0, 0, 0, 0.4f);

        GameObject knobObject = CreateImage(
            "Joystick Knob",
            baseObject.transform,
            Vector2.zero,
            new Vector2(70, 70)
        );

        knob = knobObject.GetComponent<RectTransform>();
        knob.anchoredPosition = Vector2.zero;
        knob.GetComponent<Image>().color = new Color(1, 0.2f, 0.2f, 0.8f);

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
            new Vector2(120, 120)
        );

        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(1, 0);
        rect.anchorMax = new Vector2(1, 0);
        rect.anchoredPosition = new Vector2(-120, 120);

        buttonObject.GetComponent<Image>().color =
            new Color(0.9f, 0.1f, 0.1f, 0.8f);

        Button button = buttonObject.AddComponent<Button>();
        button.onClick.AddListener(() =>
        {
            if (player != null)
                player.RequestMobileJump();
        });

        GameObject label = new GameObject("JUMP");
        label.transform.SetParent(buttonObject.transform, false);

        Text text = label.AddComponent<Text>();
        text.text = "JUMP";
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");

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

            knob.anchoredPosition = input * 45f;

            if (controller != null)
                controller.SetMobileInput(input);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        knob.anchoredPosition = Vector2.zero;

        if (controller != null)
            controller.SetMobileInput(Vector2.zero);
    }
}
