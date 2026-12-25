using UnityEngine;
using UnityEngine.UI;

// HUD ligero para mostrar vida y combatientes restantes.
public class BattleHUD : MonoBehaviour
{
    private Text healthText;
    private Text aliveText;
    private Health playerHealth;
    private GameManager gameManager;

    private void Start()
    {
        playerHealth = GameObject.FindGameObjectWithTag("Player")?.GetComponent<Health>();
        gameManager = FindObjectOfType<GameManager>();

        GameObject canvasObject = new GameObject("ProjectBattle_HUD",
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        healthText = CreateLabel("Health", canvas.transform,
            new Vector2(0.03f, 0.94f), new Vector2(420f, 70f), 34);
        aliveText = CreateLabel("Alive", canvas.transform,
            new Vector2(0.97f, 0.94f), new Vector2(420f, 70f), 34);
        aliveText.alignment = TextAnchor.UpperRight;
    }

    private void Update()
    {
        if (healthText != null && playerHealth != null)
            healthText.text = "VIDA: " + Mathf.CeilToInt(playerHealth.CurrentHealth);
        if (aliveText != null && gameManager != null)
            aliveText.text = "VIVOS: " + gameManager.AliveCount;
    }

    private static Text CreateLabel(string objectName, Transform parent,
        Vector2 anchor, Vector2 size, int fontSize)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.sizeDelta = size;
        Text text = go.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.fontStyle = FontStyle.Bold;
        text.color = Color.white;
        text.alignment = TextAnchor.UpperLeft;
        text.raycastTarget = false;
        return text;
    }
}