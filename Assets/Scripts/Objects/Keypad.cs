using System;
using UnityEngine;

public class Keypad : MonoBehaviour
{
    [SerializeField] private int[] code = { 4, 2, 7, 1 };

    public event Action Solved;
    public event Action Wrong;

    public int[] Code => code;

    private KeypadLogic logic;

    private void Awake()
    {
        if (code == null || code.Length == 0)
        {
            Debug.LogError($"[{name}] Inspector field \"{nameof(code)}\" is empty on Keypad.", this);
            enabled = false;
            return;
        }
        logic = new KeypadLogic(code);
        logic.Solved += () => Solved?.Invoke();
        logic.Wrong += () => Wrong?.Invoke();
    }

    public void Press(int digit)
    {
        if (logic != null) logic.Press(digit);
    }
}
