using UnityEngine;

public class InteractiveLamp : MonoBehaviour, IInteractable
{
    [SerializeField] private Light lampLight;
    [SerializeField] private bool startOn = false;

    public string Prompt
    {
        get
        {
            if (lampLight == null) return "";

            return lampLight.enabled
                ? "Appuyez sur E pour éteindre la lampe"
                : "Appuyez sur E pour allumer la lampe";
        }
    }

    private void Awake()
    {
        if (lampLight == null)
        {
            Debug.LogError(
                $"[{name}] Le champ lampLight est vide.",
                this
            );

            enabled = false;
            return;
        }

        lampLight.enabled = startOn;
    }

    public void Interact(Interactor who)
    {
        if (lampLight == null) return;

        lampLight.enabled = !lampLight.enabled;
    }
}