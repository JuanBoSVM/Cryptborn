using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Manager<GameManager>
{
    private const string GemsKey = "Cryptborn.Player.Gems";
    private const string LegacyBarrelsKey = "Cryptborn.Player.Barrels";
    private const string CompletedLevelsKey = "Cryptborn.Progression.CompletedLevels";
    private const string AttackUpgradeKey = "Cryptborn.Player.AttackUpgrades";
    private const string HealthUpgradeKey = "Cryptborn.Player.HealthUpgrades";
    private const string SpeedUpgradeKey = "Cryptborn.Player.SpeedUpgrades";
    private const string AttackRateUpgradeKey = "Cryptborn.Player.AttackRateUpgrades";
    private const int LevelsPerEnemyTier = 5;
    private const float EnemyStrengthIncreasePerTier = 0.2f;

    public const int SummonCost = 10;

    private int m_Gems;
    private int m_CompletedLevels;
    private int m_AttackUpgradeRank;
    private int m_HealthUpgradeRank;
    private int m_SpeedUpgradeRank;
    private int m_AttackRateUpgradeRank;

    public static event Action<int> GemsChanged;
    public static event Action PlayerStatsChanged;

    public static int Gems => Instance.m_Gems;
    public static int CompletedLevels => Instance.m_CompletedLevels;
    public static int EnemyTier => CompletedLevels / LevelsPerEnemyTier;
    public static int LevelsUntilNextEnemyTier => LevelsPerEnemyTier - (CompletedLevels % LevelsPerEnemyTier);
    public static float EnemyStrengthMultiplier => 1f + EnemyTier * EnemyStrengthIncreasePerTier;
    public static float PlayerDamageBonus => Instance.m_AttackUpgradeRank * 0.25f;
    public static float PlayerHealthBonus => Instance.m_HealthUpgradeRank * 2f;
    public static float PlayerSpeedBonus => Instance.m_SpeedUpgradeRank * 0.5f;
    public static float PlayerAttackRateBonus => Instance.m_AttackRateUpgradeRank * 0.1f;

    public static void AddGems(int amount)
    {
        if (amount < 0)
        {
            Debug.LogWarning("Cannot add a negative amount of gems.");
            return;
        }

        GameManager manager = Instance;
        if (amount > int.MaxValue - manager.m_Gems)
        {
            manager.m_Gems = int.MaxValue;
        }
        else
        {
            manager.m_Gems += amount;
        }

        manager.SaveGems();
        GemsChanged?.Invoke(manager.m_Gems);
    }

    public static bool TrySpendGems(int amount)
    {
        if (amount <= 0)
        {
            Debug.LogWarning("The amount of gems to spend must be greater than zero.");
            return false;
        }

        GameManager manager = Instance;
        if (manager.m_Gems < amount)
        {
            return false;
        }

        manager.m_Gems -= amount;
        manager.SaveGems();
        GemsChanged?.Invoke(manager.m_Gems);
        return true;
    }

    public static void ResetProgress()
    {
        GameManager manager = Instance;
        manager.m_Gems = 0;
        manager.m_CompletedLevels = 0;
        manager.m_AttackUpgradeRank = 0;
        manager.m_HealthUpgradeRank = 0;
        manager.m_SpeedUpgradeRank = 0;
        manager.m_AttackRateUpgradeRank = 0;
        manager.SaveProgression();
        manager.SaveGems();
        GemsChanged?.Invoke(manager.m_Gems);
        PlayerStatsChanged?.Invoke();
    }

    public static bool TrySummon(out string reward)
    {
        GameManager manager = Instance;
#if UNITY_EDITOR

#else

        if (!TrySpendGems(SummonCost))
        {
            reward = $"A summon costs {SummonCost} gems. You have {manager.m_Gems}.";
            return false;
        }

#endif

        switch (UnityEngine.Random.Range(0, 6))
        {
            case 0:
                AddGems(1);
                reward = "Consolation prize: 1 gem returned.";
                break;
            case 1:
                AddGems(2);
                reward = "Consolation prize: 2 gems returned.";
                break;
            case 2:
                manager.m_AttackUpgradeRank = IncrementRank(manager.m_AttackUpgradeRank);
                reward = $"Attack damage +0.25 (rank {manager.m_AttackUpgradeRank})";
                break;
            case 3:
                manager.m_HealthUpgradeRank = IncrementRank(manager.m_HealthUpgradeRank);
                reward = $"Max health +2 (rank {manager.m_HealthUpgradeRank})";
                break;
            case 4:
                manager.m_SpeedUpgradeRank = IncrementRank(manager.m_SpeedUpgradeRank);
                reward = $"Move speed +0.5 (rank {manager.m_SpeedUpgradeRank})";
                break;
            default:
                manager.m_AttackRateUpgradeRank = IncrementRank(manager.m_AttackRateUpgradeRank);
                reward = $"Attack rate +0.1 (rank {manager.m_AttackRateUpgradeRank})";
                break;
        }

        manager.SaveProgression();
        PlayerStatsChanged?.Invoke();
        return true;
    }

    private static int IncrementRank(int rank)
    {
        return rank < int.MaxValue ? rank + 1 : rank;
    }

    private void RecordLevelCompleted()
    {
        if (m_CompletedLevels < int.MaxValue) { m_CompletedLevels++; }
        SaveProgression();
    }

    private void SaveProgression()
    {
        PlayerPrefs.SetInt(CompletedLevelsKey, m_CompletedLevels);
        PlayerPrefs.SetInt(AttackUpgradeKey, m_AttackUpgradeRank);
        PlayerPrefs.SetInt(HealthUpgradeKey, m_HealthUpgradeRank);
        PlayerPrefs.SetInt(SpeedUpgradeKey, m_SpeedUpgradeRank);
        PlayerPrefs.SetInt(AttackRateUpgradeKey, m_AttackRateUpgradeRank);
        PlayerPrefs.Save();
    }

    private void SaveGems()
    {
        PlayerPrefs.SetInt(GemsKey, m_Gems);
        PlayerPrefs.Save();
    }

    protected override void Awake()
    {
        base.Awake();
        if (PlayerPrefs.HasKey(GemsKey))
        {
            m_Gems = Mathf.Max(0, PlayerPrefs.GetInt(GemsKey, 0));
        }
        else
        {
            m_Gems = Mathf.Max(0, PlayerPrefs.GetInt(LegacyBarrelsKey, 0));
            PlayerPrefs.SetInt(GemsKey, m_Gems);
            PlayerPrefs.DeleteKey(LegacyBarrelsKey);
            PlayerPrefs.Save();
        }
        m_CompletedLevels = Mathf.Max(0, PlayerPrefs.GetInt(CompletedLevelsKey, 0));
        m_AttackUpgradeRank = Mathf.Max(0, PlayerPrefs.GetInt(AttackUpgradeKey, 0));
        m_HealthUpgradeRank = Mathf.Max(0, PlayerPrefs.GetInt(HealthUpgradeKey, 0));
        m_SpeedUpgradeRank = Mathf.Max(0, PlayerPrefs.GetInt(SpeedUpgradeKey, 0));
        m_AttackRateUpgradeRank = Mathf.Max(0, PlayerPrefs.GetInt(AttackRateUpgradeKey, 0));
        GemsChanged?.Invoke(m_Gems);
    }

    private void AdvanceToNextScene()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextSceneIndex >= SceneManager.sceneCountInBuildSettings)
        {
            nextSceneIndex = 1;
        }

        SceneManager.LoadScene(nextSceneIndex);
        SoundManager.StartMusic(GetMusicIdForScene(nextSceneIndex));
    }

    public static void HandleDungeonExit()
    {
        GameManager manager = Instance;
        manager.RecordLevelCompleted();
        AddGems(1);
        manager.AdvanceToNextScene();
    }

    public static void StartGame()
    {
        Instance.AdvanceToNextScene();
    }

    public static void ReturnToHub()
    {
        SceneManager.LoadScene("SCN_Hub");
        SoundManager.StartMusic(0);
    }

    public static void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;

#else
        Application.Quit();

#endif
    }

    public static void ReturnToTitle()
    {
        SceneManager.LoadScene(0);
        SoundManager.StartMusic(GetMusicIdForScene(0));
    }

    private static int GetMusicIdForScene(int sceneIndex)
    {
        return sceneIndex <= 1 ? 0 : 1;
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "SCN_Hub")
        {
            MenuManager.Instance.ShowMenu<HubMenu>();
        }
        else if (scene.name == "SCN_Menu_Main")
        {
            MenuManager.Instance.ShowMenu<MainMenu>();
        }
        else
        {
            MenuManager.Instance.HideCurrentMenu();
        }
    }

    private void Start()
    {
        SoundManager.StartMusic(GetMusicIdForScene(SceneManager.GetActiveScene().buildIndex));
    }
}
