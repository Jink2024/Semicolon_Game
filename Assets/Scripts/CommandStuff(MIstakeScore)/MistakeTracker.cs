using System.Collections.Generic;
using UnityEngine;
using TMPro;


// 3. The Invoker & Receiver (Attach this to GameManager)
public class MistakeTracker : MonoBehaviour
{
    public int wrongPlacementsCount = 0;
    public TextMeshProUGUI mistakeCounterText; // Optional: Drag a UI Text here to show the score

    private Stack<IMistakeCommand> mistakeHistory = new Stack<IMistakeCommand>();

    public void RecordWrongPlacement(string slotName)
    {
        IMistakeCommand command = new AddMistakeCommand(this, slotName);
        command.Execute();
        mistakeHistory.Push(command);
    }

    // Bonus: Call this if the player uses an "Eraser" power-up to undo a mistake
    public void UndoLastMistake()
    {
        if (mistakeHistory.Count > 0)
        {
            IMistakeCommand lastCommand = mistakeHistory.Pop();
            lastCommand.Undo();
        }
    }

    public void IncrementMistakes(int amount)
    {
        wrongPlacementsCount += amount;

        if (mistakeCounterText != null)
        {
            mistakeCounterText.text = $"Mistakes: {wrongPlacementsCount}";
        }
    }
}