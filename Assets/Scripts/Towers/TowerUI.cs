using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TowerUI : MonoBehaviour
{
    public static TowerUI Instance;

    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Dropdown targetDropdown;

    public Tower CurrentTower { get; private set; }

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);

        targetDropdown.ClearOptions();
        targetDropdown.AddOptions(new List<string>
        {
            "First", "Last", "Close", "Strong"
        });
        targetDropdown.onValueChanged.AddListener(OnTargetModeChanged);
    }

    public void Show(Tower tower)
    {
        CurrentTower = tower;
        panel.SetActive(true);

        targetDropdown.SetValueWithoutNotify((int)tower.TargetMode);
    }

    public void Hide()
    {
        panel.SetActive(false);
        CurrentTower = null;
    }

    void OnTargetModeChanged(int index)
    {
        CurrentTower?.SetTargetMode((TargetMode)index);
    }

    public void SellButton()
    {
        CurrentTower?.Sell();
        Hide();
    }
}
