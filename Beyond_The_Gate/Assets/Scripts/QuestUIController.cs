using UnityEngine;
using TMPro;

public class QuestUIController : MonoBehaviour
{
    public enum QuestStage
    {
        None,
        FusesQuest,
        CarRepairQuest
    }

    [Header("Link ot UI")]
    [SerializeField] private TextMeshProUGUI questText;

    [Header("Target number of items")]
    [SerializeField] private int requiredFuses = 3;
    [SerializeField] private int requiredFuelCans = 3;
    [SerializeField] private int requiredBatteries = 1;
    [SerializeField] private int requiredVirusSamples = 1;

    private int currentFuses = 0;
    private int currentFuelCans = 0;
    private int currentBatteries = 0;
    private int currentVirusSamples = 0;
    private QuestStage activeStage = QuestStage.None;

    // 1. Launching the first quest 
    public void StartFusesQuest()
    {
        activeStage = QuestStage.FusesQuest;
        if (questText != null) questText.gameObject.SetActive(true);
        RefreshUI();
    }

    // 2. Starting the second quest 
    public void StartCarRepairQuest()
    {
        activeStage = QuestStage.CarRepairQuest;
        if (questText != null) questText.gameObject.SetActive(true);
        RefreshUI();
    }

    // 3. Hide task UI 
    public void HideQuestUI()
    {
        activeStage = QuestStage.None;
        if (questText != null) questText.gameObject.SetActive(false);
    }

    // methods for adding selected items 
    public void AddFuse()
    {
        currentFuses = Mathf.Clamp(currentFuses + 1, 0, requiredFuses);
        RefreshUI();
    }

    public void AddFuelCan()
    {
        currentFuelCans = Mathf.Clamp(currentFuelCans + 1, 0, requiredFuelCans);
        RefreshUI();
    }

    public void AddBattery()
    {
        currentBatteries = Mathf.Clamp(currentBatteries + 1, 0, requiredBatteries);
        RefreshUI();
    }

    public void AddVirusSample()
    {
        currentVirusSamples = Mathf.Clamp(currentVirusSamples + 1, 0, requiredVirusSamples);
        RefreshUI();
    }

    private void RefreshUI()
    {
        if (questText == null) return;

        if (activeStage == QuestStage.FusesQuest)
        {
            questText.text = $"<b>Objective:</b>\n" +
                             $"• Fuses: {currentFuses}/{requiredFuses}";
        }
        else if (activeStage == QuestStage.CarRepairQuest)
        {
            questText.text = $"<b>Objective:</b>\n" +
                             $"• Fuel Cans: {currentFuelCans}/{requiredFuelCans}\n" +
                             $"• Car Battery: {currentBatteries}/{requiredBatteries}\n" +
                             $"• Virus Sample: {currentVirusSamples}/{requiredVirusSamples}";
        }
    }
}