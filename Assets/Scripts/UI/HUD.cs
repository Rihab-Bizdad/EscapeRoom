using System.Collections;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private Interactor interactor;
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private Keypad keypad;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private TMP_Text promptText;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private TMP_Text winText;
    [SerializeField] private float messageSeconds = 2f;

    private Coroutine messageRoutine;

    private void Awake()
    {
        bool ok = RefCheck.Require(interactor, this, nameof(interactor))
                & RefCheck.Require(inventory, this, nameof(inventory))
                & RefCheck.Require(keypad, this, nameof(keypad))
                & RefCheck.Require(gameManager, this, nameof(gameManager))
                & RefCheck.Require(promptText, this, nameof(promptText))
                & RefCheck.Require(messageText, this, nameof(messageText))
                & RefCheck.Require(winPanel, this, nameof(winPanel))
                & RefCheck.Require(winText, this, nameof(winText));
        if (!ok) { enabled = false; return; }

        promptText.text = "";
        messageText.text = "";
        winPanel.SetActive(false);
    }

    private void OnEnable()
    {
        interactor.PromptChanged += ShowPrompt;
        interactor.MessageRaised += ShowMessage;
        inventory.Items.ItemAdded += OnItemAdded;
        keypad.Wrong += OnWrong;
        keypad.Solved += OnSolved;
        gameManager.Won += ShowWin;
    }

    private void OnDisable()
    {
        if (interactor == null || inventory == null || keypad == null || gameManager == null) return;
        interactor.PromptChanged -= ShowPrompt;
        interactor.MessageRaised -= ShowMessage;
        inventory.Items.ItemAdded -= OnItemAdded;
        keypad.Wrong -= OnWrong;
        keypad.Solved -= OnSolved;
        gameManager.Won -= ShowWin;
    }

    private void ShowPrompt(string text) => promptText.text = text;
    private void OnItemAdded(string item) => ShowMessage($"Picked up: {item}");
    private void OnWrong() => ShowMessage("Wrong code");
    private void OnSolved() => ShowMessage("Click! Something unlocked");

    private void ShowMessage(string text)
    {
        if (messageRoutine != null) StopCoroutine(messageRoutine);
        messageRoutine = StartCoroutine(MessageCoroutine(text));
    }

    private IEnumerator MessageCoroutine(string text)
    {
        messageText.text = text;
        yield return new WaitForSeconds(messageSeconds);
        messageText.text = "";
    }

    private void ShowWin(float seconds)
    {
        promptText.text = "";
        winPanel.SetActive(true);
        winText.text = $"You escaped!\nTime: {seconds:F1} s\nPress R to restart";
    }
}
