using System.Collections.Generic;
using UnityEngine;
using TMPro;

// 1. The Command Interface
public interface IMistakeCommand
{
    void Execute();
    void Undo();
}