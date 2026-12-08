using UnityEngine;

public class UnlockManager : PersistentSingleton<UnlockManager>
{
    private const string Level2Key = "Level2Unlocked";
    private const string Level3Key = "Level3Unlocked";

    public bool level2Unlocked
    {
        get => PlayerPrefs.GetInt(Level2Key, 0) == 1;
        set { PlayerPrefs.SetInt(Level2Key, value ? 1 : 0); PlayerPrefs.Save(); }
    }

    public bool level3Unlocked
    {
        get => PlayerPrefs.GetInt(Level3Key, 0) == 1;
        set { PlayerPrefs.SetInt(Level3Key, value ? 1 : 0); PlayerPrefs.Save(); }
    }

    [ContextMenu("Reset Unlocks")]
    public void ResetUnlocks()
    {
        PlayerPrefs.DeleteKey(Level2Key);
        PlayerPrefs.DeleteKey(Level3Key);
        PlayerPrefs.Save();
    }
}
