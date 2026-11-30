using UnityEngine;
using UnityEngine.UIElements;

public class HubMenu : Menu
{
    private Button m_NewRunButton;
    private Button m_SummonButton;
    private Button m_BackButton;
    private Label m_StatusLabel;

    private void GetComponents()
    {
        m_NewRunButton = GetButtonByName("NewRun");
        m_SummonButton = GetButtonByName("Summon");
        m_BackButton = GetButtonByName("Back");
        m_StatusLabel = m_RootVisualElement.Q<Label>("Status");
    }

    private bool ValidateComponents()
    {
        bool allComponentsValid = true;

        if (m_NewRunButton == null)
        {
            Debug.LogError("New Run button is missing in the HubMenu.", this);
            allComponentsValid = false;
        }

        if (m_SummonButton == null)
        {
            Debug.LogError("Summon button is missing in the HubMenu.", this);
            allComponentsValid = false;
        }

        if (m_BackButton == null)
        {
            Debug.LogError("Back button is missing in the HubMenu.", this);
            allComponentsValid = false;
        }

        if (m_StatusLabel == null)
        {
            Debug.LogError("Status label is missing in the HubMenu.", this);
            allComponentsValid = false;
        }

        return allComponentsValid;
    }

    private void LinkButtonEvents()
    {
        m_NewRunButton.clicked += OnNewRunButtonClicked;
        m_SummonButton.clicked += OnSummonButtonClicked;
        m_BackButton.clicked += OnBackButtonClicked;
    }

    private void UnlinkButtonEvents()
    {
        m_NewRunButton.clicked -= OnNewRunButtonClicked;
        m_SummonButton.clicked -= OnSummonButtonClicked;
        m_BackButton.clicked -= OnBackButtonClicked;
    }

    private void OnNewRunButtonClicked()
    {
        MenuManager.Instance.HideCurrentMenu();
        GameManager.StartGame();
    }

    private void OnSummonButtonClicked()
    {
        if (GameManager.TrySummon(out string reward))
        {
            UpdateStatus($"Summon: {reward}");
            return;
        }

        UpdateStatus(reward);
    }

    private void UpdateStatus(string message = null)
    {
        if (m_StatusLabel == null) { return; }

        m_StatusLabel.text = message ?? $"Pull cost: {GameManager.SummonCost} gems\nLevels completed: {GameManager.CompletedLevels}\nEnemy tier: {GameManager.EnemyTier}\nNext increase in: {GameManager.LevelsUntilNextEnemyTier} level(s)";
    }

    private void OnBackButtonClicked()
    {
        MenuManager.Instance.HideCurrentMenu();
        GameManager.ReturnToTitle();
    }

    protected override void Awake()
    {
        base.Awake();
        GetComponents();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        GetComponents();
        if (ValidateComponents())
        {
            LinkButtonEvents();
            UpdateStatus();
        }
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        if (ValidateComponents()) { UnlinkButtonEvents(); }
    }
}
