using UnityEngine;
using TMPro;

public enum FeedbackType { WrongSpot, IndependentClauseError, ListError }

public class GrammarUIFactory : MonoBehaviour
{
    [Header("UI Prefabs")]
    public GameObject wrongSpotPopupPrefab;
    //public GameObject clauseErrorPopupPrefab;

    [Header("Canvas Parent")]
    public Transform canvasTransform; // Drag your main UI Canvas here

    public GameObject CreateWrongSpotUI(FeedbackType type, string customHint)
    {
        GameObject prefabToSpawn = null;

        switch (type)
        {
            case FeedbackType.WrongSpot:
                prefabToSpawn = wrongSpotPopupPrefab;
                break;
            case FeedbackType.IndependentClauseError:
                prefabToSpawn = clauseErrorPopupPrefab;
                break;
        }

        if (prefabToSpawn != null)
        {
            GameObject popup = Instantiate(prefabToSpawn, canvasTransform);

            // Set the hint text on the UI prefab
            TextMeshProUGUI textUI = popup.GetComponentInChildren<TextMeshProUGUI>();
            if (textUI != null)
            {
                textUI.text = customHint;
            }

            // Optional: Automatically destroy the popup after 3 seconds
            Destroy(popup, 3f);

            return popup;
        }

        return null;
    }
}