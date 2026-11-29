using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Manager<GameManager>
{
    private const string BarrelsKey = "Cryptborn.Player.Barrels";

    private int m_Barrels;

    public static event Action<int> BarrelsChanged;

    public static int Barrels => Instance.m_Barrels;

    public static void AddBarrels(int amount)
    {
        if (amount < 0)
        {
            Debug.LogWarning("Cannot add a negative amount of barrels.");
            return;
        }

        GameManager manager = Instance;
        if (amount > int.MaxValue - manager.m_Barrels)
        {
            manager.m_Barrels = int.MaxValue;
        }
        else
        {
            manager.m_Barrels += amount;
        }

        manager.SaveBarrels();
        BarrelsChanged?.Invoke(manager.m_Barrels);
    }

    public static bool TrySpendBarrels(int amount)
    {
        if (amount <= 0)
        {
            Debug.LogWarning("The amount of barrels to spend must be greater than zero.");
            return false;
        }

        GameManager manager = Instance;
        if (manager.m_Barrels < amount)
        {
            return false;
        }

        manager.m_Barrels -= amount;
        manager.SaveBarrels();
        BarrelsChanged?.Invoke(manager.m_Barrels);
        return true;
    }

    private void SaveBarrels()
    {
        PlayerPrefs.SetInt(BarrelsKey, m_Barrels);
        PlayerPrefs.Save();
    }

    protected override void Awake()
    {
        base.Awake();
        m_Barrels = Mathf.Max(0, PlayerPrefs.GetInt(BarrelsKey, 0));
        BarrelsChanged?.Invoke(m_Barrels);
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

        Instance.AdvanceToNextScene();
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
