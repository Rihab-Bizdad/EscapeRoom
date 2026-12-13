using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private ExitTrigger exitTrigger;
    [SerializeField] private Behaviour[] scriptsToDisableOnWin;   // FPSInput, MouseLook, Interactor
    [SerializeField] private KeyCode restartKey = KeyCode.R;

    public event Action<float> Won;   // elapsed seconds

    private float elapsed;
    private bool finished;

    private void Awake()
    {
        if (!RefCheck.Require(exitTrigger, this, nameof(exitTrigger))) enabled = false;
    }

    private void OnEnable()
    {
        if (exitTrigger != null) exitTrigger.Reached += OnReached;
    }

    private void OnDisable()
    {
        if (exitTrigger != null) exitTrigger.Reached -= OnReached;
    }

    private void Update()
    {
        if (!finished) elapsed += Time.deltaTime;
        if (Input.GetKeyDown(restartKey))
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnReached()
    {
        if (finished) return;     // win screen only once, timer stopped
        finished = true;

        foreach (var s in scriptsToDisableOnWin)
            if (s != null) s.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Won?.Invoke(elapsed);
    }
}
