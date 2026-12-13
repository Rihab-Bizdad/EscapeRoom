using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>Plain C# rule class: compares the typed digits with the code.</summary>
public class KeypadLogic
{
    private readonly List<int> code;
    private readonly List<int> entered = new List<int>();
    private bool solved;

    public event Action Solved;
    public event Action Wrong;

    public int EnteredCount => entered.Count;
    public bool IsSolved => solved;

    public KeypadLogic(IEnumerable<int> code)
    {
        this.code = new List<int>(code);
    }

    public void Press(int digit)
    {
        if (solved || code.Count == 0) return;   // right code works only once

        entered.Add(digit);
        if (entered.Count < code.Count) return;

        bool ok = entered.SequenceEqual(code);
        entered.Clear();                         // a wrong code resets the keypad

        if (ok)
        {
            solved = true;
            Solved?.Invoke();
        }
        else
        {
            Wrong?.Invoke();
        }
    }
}
