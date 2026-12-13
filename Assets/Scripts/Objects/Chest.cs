using UnityEngine;

public class Chest : MonoBehaviour, IInteractable
{
    [SerializeField] private Keypad keypad;
    [SerializeField] private Transform lid;
    [SerializeField] private GameObject contents;      // the ExitKey, inactive at start
    [SerializeField] private float openAngle = -100f;  // rotation around local X
    [SerializeField] private float duration = 1f;

    private InteractState state = InteractState.Locked;
    private Quaternion openRotation;

    public string Prompt
    {
        get
        {
            switch (state)
            {
                case InteractState.Locked: return "Chest locked: enter the code";
                case InteractState.Closed: return "Press E to open the chest";
                default: return "";
            }
        }
    }

    private void Awake()
    {
        bool ok = RefCheck.Require(keypad, this, nameof(keypad))
                & RefCheck.Require(lid, this, nameof(lid))
                & RefCheck.Require(contents, this, nameof(contents));
        if (!ok) { enabled = false; return; }

        openRotation = lid.localRotation * Quaternion.Euler(openAngle, 0f, 0f);
        contents.SetActive(false);
    }

    private void OnEnable()
    {
        if (keypad != null) keypad.Solved += OnSolved;
    }

    private void OnDisable()
    {
        if (keypad != null) keypad.Solved -= OnSolved;
    }

    private void OnSolved()
    {
        if (state == InteractState.Locked) state = InteractState.Closed;
    }

    public void Interact(Interactor who)
    {
        if (state == InteractState.Locked) { who.RaiseMessage("Locked: find the code"); return; }
        if (state != InteractState.Closed) return;

        state = InteractState.Opening;
        contents.SetActive(true);
        StartCoroutine(Animate.RotateLocal(lid, openRotation, duration,
                                           () => state = InteractState.Open));
    }
}
