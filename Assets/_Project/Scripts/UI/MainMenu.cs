using UnityEngine;
using UnityEngine.UIElements;

public class MainMenu : Menu
{
    Button m_PlayButton;
    Button m_SettingsButton;
    Button m_ResetProgressButton;
    Button m_ExitButton;
    private bool m_IsConfirmingProgressReset;

    private void GetComponents()
    {
        m_PlayButton = GetButtonByName("Play");
        m_SettingsButton = GetButtonByName("Settings");
        m_ResetProgressButton = GetButtonByName("ResetProgress");
        m_ExitButton = GetButtonByName("Exit");
    }

    private bool ValidateComponents()
    {
        bool allComponentsValid = true;

        if (m_PlayButton == null)
        {
            Debug.LogError("Play button is missing in the MainMenu.");
            allComponentsValid = false;
        }

        if (m_SettingsButton == null)
        {
            Debug.LogError("Settings button is missing in the MainMenu.");
            allComponentsValid = false;
        }

        if (m_ResetProgressButton == null)
        {
            Debug.LogError("Reset Progress button is missing in the MainMenu.");
            allComponentsValid = false;
        }

        if (m_ExitButton == null)
        {
            Debug.LogError("Exit button is missing in the MainMenu.");
            allComponentsValid = false;
        }

        return allComponentsValid;
    }

    private void LinkButtonEvents()
    {
        m_PlayButton.clicked += OnPlayButtonClicked;
        m_SettingsButton.clicked += OnSettingsButtonClicked;
        m_ResetProgressButton.clicked += OnResetProgressButtonClicked;
        m_ExitButton.clicked += OnExitButtonClicked;
    }

    private void UnLinkButtonEvents()
    {
        m_PlayButton.clicked -= OnPlayButtonClicked;
        m_SettingsButton.clicked -= OnSettingsButtonClicked;
        m_ResetProgressButton.clicked -= OnResetProgressButtonClicked;
        m_ExitButton.clicked -= OnExitButtonClicked;
    }

    private void OnPlayButtonClicked()
    {
        CancelProgressResetConfirmation();
        MenuManager.Instance.HideCurrentMenu();
        GameManager.StartGame();
    }

    private void OnSettingsButtonClicked()
    {
        CancelProgressResetConfirmation();
        MenuManager.Instance.ShowMenu<SettingsMenu>();
    }

    private void OnResetProgressButtonClicked()
    {
        if (!m_IsConfirmingProgressReset)
        {
            m_IsConfirmingProgressReset = true;
            m_ResetProgressButton.text = "Confirm Reset Progress";
            return;
        }

        GameManager.ResetProgress();
        m_IsConfirmingProgressReset = false;
        m_ResetProgressButton.text = "Reset Progress";
    }

    private void CancelProgressResetConfirmation()
    {
        if (!m_IsConfirmingProgressReset) { return; }

        m_IsConfirmingProgressReset = false;
        if (m_ResetProgressButton != null) { m_ResetProgressButton.text = "Reset Progress"; }
    }

    private void OnExitButtonClicked()
    {
        CancelProgressResetConfirmation();
        GameManager.ExitGame();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        GetComponents();
        if (ValidateComponents()) { LinkButtonEvents(); }
    }

    protected override void OnDisable()
    {
        CancelProgressResetConfirmation();
        base.OnDisable();
        if (ValidateComponents()) { UnLinkButtonEvents(); }
    }

    protected override void Awake()
    {
        base.Awake();
        GetComponents();
    }

    protected override void Start()
    {
        base.Start();
        ValidateComponents();
    }
}
