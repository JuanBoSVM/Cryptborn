using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class GemCounter : MonoBehaviour
{
    private const string MainMenuScene = "SCN_Menu_Main";

    [SerializeField]
    private EntityData m_PlayerData;

    private UIDocument m_UIDocument;
    private Label m_GemCountLabel;
    private Label m_AttackStatLabel;
    private Label m_HealthStatLabel;
    private Label m_SpeedStatLabel;
    private Label m_AttackRateStatLabel;
    private bool m_IsInitialized;

    private void Awake()
    {
        if (!TryGetComponent(out m_UIDocument))
        {
            Debug.LogError("UIDocument is missing from the GemCounter.", this);
            enabled = false;
        }
    }

    private void Start()
    {
        if (m_UIDocument.rootVisualElement == null)
        {
            Debug.LogError("UIDocument root is not initialized for the GemCounter.", this);
            enabled = false;
            return;
        }

        m_GemCountLabel = m_UIDocument.rootVisualElement.Q<Label>("GemCount");
        m_AttackStatLabel = m_UIDocument.rootVisualElement.Q<Label>("AttackStat");
        m_HealthStatLabel = m_UIDocument.rootVisualElement.Q<Label>("HealthStat");
        m_SpeedStatLabel = m_UIDocument.rootVisualElement.Q<Label>("SpeedStat");
        m_AttackRateStatLabel = m_UIDocument.rootVisualElement.Q<Label>("AttackRateStat");
        if (m_GemCountLabel == null || m_AttackStatLabel == null || m_HealthStatLabel == null
            || m_SpeedStatLabel == null || m_AttackRateStatLabel == null)
        {
            Debug.LogError("One or more required labels are missing from the GemCounter UI.", this);
            enabled = false;
            return;
        }

        if (m_PlayerData == null)
        {
            Debug.LogError("Player EntityData is not assigned in the GemCounter.", this);
            enabled = false;
            return;
        }

        m_IsInitialized = true;
        SubscribeToUpdates();
        UpdateGemCount(GameManager.Gems);
        UpdatePlayerStats();
        UpdateVisibility(SceneManager.GetActiveScene());
    }

    private void OnEnable()
    {
        if (!m_IsInitialized) { return; }

        SubscribeToUpdates();
        UpdateGemCount(GameManager.Gems);
        UpdatePlayerStats();
        UpdateVisibility(SceneManager.GetActiveScene());
    }

    private void OnDisable()
    {
        GameManager.GemsChanged -= UpdateGemCount;
        GameManager.PlayerStatsChanged -= UpdatePlayerStats;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void SubscribeToUpdates()
    {
        GameManager.GemsChanged += UpdateGemCount;
        GameManager.PlayerStatsChanged += UpdatePlayerStats;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateVisibility(scene);
    }

    private void UpdateGemCount(int gems)
    {
        m_GemCountLabel.text = $"Gems: {gems}";
    }

    private void UpdatePlayerStats()
    {
        m_AttackStatLabel.text = $"Attack: {m_PlayerData.m_AttackDamage + GameManager.PlayerDamageBonus:0.##}";
        m_HealthStatLabel.text = $"Max Health: {m_PlayerData.m_MaxHealth + GameManager.PlayerHealthBonus:0.##}";
        float baseSpeed = Mathf.Max(0f, m_PlayerData.maxSpeed);
        float playerSpeed = Mathf.Min(baseSpeed + GameManager.PlayerSpeedBonus, baseSpeed * 2f);
        m_SpeedStatLabel.text = $"Move Speed: {playerSpeed:0.##}";
        m_AttackRateStatLabel.text = $"Attack Rate: {m_PlayerData.m_AttackRate + GameManager.PlayerAttackRateBonus:0.##}/s";
    }

    private void UpdateVisibility(Scene scene)
    {
        m_UIDocument.rootVisualElement.style.display = scene.name == MainMenuScene
            ? DisplayStyle.None
            : DisplayStyle.Flex;
    }
}
