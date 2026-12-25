using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Crea automáticamente una interfaz táctil para Android.
[DisallowMultipleComponent]
public class MobileControlsUI : MonoBehaviour
{
    private PlayerController player;
    private Canvas canvas;

    private void Awake()
    {
        if (!Application.isMobilePlatform) return;
        player = GetComponent<PlayerController>();
        CreateInterface();
    }

    private void CreateInterface()
    {
        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem",
                typeof(EventSystem), typeof(StandaloneInputModule));
        }

        GameObject canvasObject = new GameObject("ProjectBattle_MobileControls",
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        // Zona derecha para girar la cámara. Los botones quedan por encima.
        Image lookArea = MakeImage("CameraLookArea", canvas.transform,
            new Color(1, 1, 1, 0.015f));
        RectTransform lookRect = lookArea.rectTransform;
        lookRect.anchorMin = new Vector2(0.5f, 0.08f);
        lookRect.anchorMax = new Vector2(1f, 0.92f);
        lookRect.offsetMin = Vector2.zero;
        lookRect.offsetMax = Vector2.zero;
        TouchLook look = lookArea.gameObject.AddComponent<TouchLook>();
        look.player = player;

        // Joystick inferior izquierdo.
        Image stickBase = MakeImage("JoystickBase", canvas.transform,
            new Color(0.05f, 0.08f, 0.12f, 0.48f));
        RectTransform baseRect = stickBase.rectTransform;
        baseRect.anchorMin = new Vector2(0.10f, 0.12f);
        baseRect.anchorMax = new Vector2(0.10f, 0.12f);
        baseRect.sizeDelta = new Vector2(230, 230);

        Image knob = MakeImage("JoystickKnob", stickBase.transform,
            new Color(0.75f, 0.85f, 1f, 0.72f));
        RectTransform knobRect = knob.rectTransform;
        knobRect.anchorMin = knobRect.anchorMax = new Vector2(0.5f, 0.5f);
        knobRect.sizeDelta = new Vector2(100, 100);
        knobRect.anchoredPosition = Vector2.zero;

        TouchJoystick joystick = stickBase.gameObject.AddComponent<TouchJoystick>();
        joystick.player = player;
        joystick.knob = knobRect;
        joystick.radius = 85f;

        // Acciones en el lado derecho.
        MakeButton("ATACAR", canvas.transform, new Vector2(0.88f, 0.22f),
            new Vector2(160, 160), player.Attack, new Color(0.75f, 0.16f, 0.12f, 0.88f));
        MakeButton("SALTAR", canvas.transform, new Vector2(0.73f, 0.16f),
            new Vector2(135, 135), player.Jump, new Color(0.12f, 0.42f, 0.78f, 0.88f));
    }

    private Image MakeImage(string objectName, Transform parent, Color color)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Image image = go.GetComponent<Image>();
        image.color = color;
        return image;
    }

    private void MakeButton(string label, Transform parent, Vector2 anchor,
        Vector2 size, UnityEngine.Events.UnityAction action, Color color)
    {
        Image image = MakeImage(label + "Button", parent, color);
        RectTransform rect = image.rectTransform;
        rect.anchorMin = rect.anchorMax = anchor;
        rect.sizeDelta = size;

        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);

        GameObject textObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(image.transform, false);
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = textRect.offsetMax = Vector2.zero;
        Text text = textObject.GetComponent<Text>();
        text.text = label;
        text.alignment = TextAnchor.MiddleCenter;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 30;
        text.fontStyle = FontStyle.Bold;
        text.color = Color.white;
        text.raycastTarget = false;
    }
}

public class TouchJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public PlayerController player;
    public RectTransform knob;
    public float radius = 85f;

    public void OnPointerDown(PointerEventData eventData) => UpdateStick(eventData);
    public void OnDrag(PointerEventData eventData) => UpdateStick(eventData);

    public void OnPointerUp(PointerEventData eventData)
    {
        knob.anchoredPosition = Vector2.zero;
        player.SetMoveInput(Vector2.zero);
    }

    private void UpdateStick(PointerEventData eventData)
    {
        RectTransform rect = (RectTransform)transform;
        Vector2 local;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rect, eventData.position, eventData.pressEventCamera, out local);
        Vector2 value = Vector2.ClampMagnitude(local / radius, 1f);
        knob.anchoredPosition = value * radius;
        player.SetMoveInput(value);
    }
}

public class TouchLook : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    public PlayerController player;
    private Vector2 previousPosition;

    public void OnPointerDown(PointerEventData eventData)
    {
        previousPosition = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 delta = eventData.position - previousPosition;
        previousPosition = eventData.position;
        player.SetLookInput(delta * 0.12f);
    }
}
