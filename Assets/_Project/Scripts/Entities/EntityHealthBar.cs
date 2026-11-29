using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class EntityHealthBar : MonoBehaviour
{
    [SerializeField]
    private Vector3 m_LocalOffset = new Vector3(0f, 0.75f, 0f);

    [SerializeField]
    private Vector2 m_Size = new Vector2(1f, 0.1f);

    [SerializeField]
    private Color m_BackgroundColor = new Color(0f, 0f, 0f, 0.8f);

    [SerializeField]
    private Color m_FillColor = new Color(0.2f, 0.85f, 0.25f, 1f);

    private static Sprite s_WhiteSprite;

    private EntityCombat m_EntityCombat;
    private Image m_FillImage;

    private void Awake()
    {
        m_EntityCombat = GetComponent<EntityCombat>();
        if (m_EntityCombat == null)
        {
            Debug.LogError("EntityCombat component is missing.", this);
            enabled = false;
            return;
        }

        CreateBar();
    }

    private void OnEnable()
    {
        if (m_EntityCombat == null) { return; }

        m_EntityCombat.HealthChanged += UpdateBar;
        UpdateBar(m_EntityCombat.CurrentHealth, m_EntityCombat.MaxHealth);
    }

    private void OnDisable()
    {
        if (m_EntityCombat != null) { m_EntityCombat.HealthChanged -= UpdateBar; }
    }

    private void CreateBar()
    {
        GameObject canvasObject = new GameObject("Health Bar", typeof(RectTransform), typeof(Canvas));
        canvasObject.transform.SetParent(transform, false);

        RectTransform canvasRect = (RectTransform)canvasObject.transform;
        canvasRect.localPosition = m_LocalOffset;
        canvasRect.localScale = Vector3.one * 0.01f;
        canvasRect.sizeDelta = m_Size * 100f;

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.overrideSorting = true;
        canvas.sortingOrder = 100;

        Image background = CreateImage("Background", canvasRect, m_BackgroundColor);
        m_FillImage = CreateImage("Fill", background.rectTransform, m_FillColor);
        m_FillImage.type = Image.Type.Filled;
        m_FillImage.fillMethod = Image.FillMethod.Horizontal;
        m_FillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
    }

    private static Image CreateImage(string objectName, Transform parent, Color color)
    {
        GameObject imageObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        imageObject.transform.SetParent(parent, false);

        RectTransform rectTransform = (RectTransform)imageObject.transform;
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;

        Image image = imageObject.GetComponent<Image>();
        image.sprite = GetWhiteSprite();
        image.color = color;
        return image;
    }

    private static Sprite GetWhiteSprite()
    {
        if (s_WhiteSprite == null)
        {
            Texture2D texture = Texture2D.whiteTexture;
            s_WhiteSprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), Vector2.one * 0.5f, 100f);
        }

        return s_WhiteSprite;
    }

    private void UpdateBar(float currentHealth, float maximumHealth)
    {
        if (m_FillImage == null) { return; }

        m_FillImage.fillAmount = maximumHealth > 0f ? Mathf.Clamp01(currentHealth / maximumHealth) : 0f;
    }
}
