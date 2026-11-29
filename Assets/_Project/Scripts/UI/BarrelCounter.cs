using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class BarrelCounter : MonoBehaviour
{
    private const string MainMenuScene = "SCN_Menu_Main";

    private UIDocument m_UIDocument;
    private Label m_BarrelCountLabel;
    private bool m_IsInitialized;

    private void Awake()
    {
        if (!TryGetComponent(out m_UIDocument))
        {
            Debug.LogError("UIDocument is missing from the BarrelCounter.", this);
            enabled = false;
        }
    }

    private void Start()
    {
        if (m_UIDocument.rootVisualElement == null)
        {
            Debug.LogError("UIDocument root is not initialized for the BarrelCounter.", this);
            enabled = false;
            return;
        }

        m_BarrelCountLabel = m_UIDocument.rootVisualElement.Q<Label>("BarrelCount");
        if (m_BarrelCountLabel == null)
        {
            Debug.LogError("BarrelCount label is missing from the BarrelCounter UI.", this);
            enabled = false;
            return;
        }

        m_IsInitialized = true;
        SubscribeToUpdates();
        UpdateBarrelCount(GameManager.Barrels);
        UpdateVisibility(SceneManager.GetActiveScene());
    }

    private void OnEnable()
    {
        if (!m_IsInitialized) { return; }

        SubscribeToUpdates();
        UpdateBarrelCount(GameManager.Barrels);
        UpdateVisibility(SceneManager.GetActiveScene());
    }

    private void OnDisable()
    {
        GameManager.BarrelsChanged -= UpdateBarrelCount;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void SubscribeToUpdates()
    {
        GameManager.BarrelsChanged += UpdateBarrelCount;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateVisibility(scene);
    }

    private void UpdateBarrelCount(int barrels)
    {
        m_BarrelCountLabel.text = $"Barrels: {barrels}";
    }

    private void UpdateVisibility(Scene scene)
    {
        m_UIDocument.rootVisualElement.style.display = scene.name == MainMenuScene
            ? DisplayStyle.None
            : DisplayStyle.Flex;
    }
}
