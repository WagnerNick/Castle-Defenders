using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TowerUI : MonoBehaviour
{
    public static TowerUI Instance;

    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject infoPanel;
    [SerializeField] private TMP_Dropdown targetDropdown;
    [SerializeField] private TMP_Text cost;
    [SerializeField] private TMP_Text description;

    public Tower CurrentTower { get; private set; }

    void Awake()
    {
        Instance = this;
        optionsPanel.SetActive(false);

        targetDropdown.ClearOptions();
        targetDropdown.AddOptions(new List<string>
        {
            "First", "Last", "Close", "Strong"
        });
        targetDropdown.onValueChanged.AddListener(OnTargetModeChanged);
    }

    public void OptionShow(Tower tower)
    {
        CurrentTower = tower;
        optionsPanel.SetActive(true);

        targetDropdown.SetValueWithoutNotify((int)tower.TargetMode);
    }

    public void OptionHide()
    {
        optionsPanel.SetActive(false);
        CurrentTower = null;
    }

    public void InfoShow(TowerDataSO data)
    {
        cost.text = $"Cost: {data.cost}";
        description.text = data.description;
        infoPanel.SetActive(true);
    }

    public void InfoHide()
    {
        infoPanel.SetActive(false);
    }

    void OnTargetModeChanged(int index)
    {
        CurrentTower?.SetTargetMode((TargetMode)index);
    }

    public void SellButton()
    {
        CurrentTower?.Sell();
        OptionHide();
    }
}
