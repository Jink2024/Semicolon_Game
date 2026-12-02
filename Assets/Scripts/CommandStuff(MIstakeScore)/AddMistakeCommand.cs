using System.Collections.Generic;
using UnityEngine;
using TMPro;

// 2. The Concrete Command
public class AddMistakeCommand : IMistakeCommand
{
    private MistakeTracker tracker;
    private string slotName;

    public AddMistakeCommand(MistakeTracker tracker, string slotName)
    {
        this.tracker = tracker;
        this.slotName = slotName;
    }

    public void Execute()
    {
        tracker.IncrementMistakes(1);
        Debug.Log($"Mistake recorded at: {slotName}");
    }

    public void Undo()
    {
        tracker.IncrementMistakes(-1);
        Debug.Log($"Undid mistake at: {slotName}");
    }
}