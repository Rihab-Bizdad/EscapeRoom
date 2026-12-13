using UnityEngine;
using UnityEngine.Rendering;

public class CameraViewToggle : MonoBehaviour
{
    [SerializeField] private Camera firstPersonCamera;
    [SerializeField] private Camera thirdPersonCamera;
    [SerializeField] private GameObject characterVisual;
    [SerializeField] private Interactor interactor;

    private Renderer[] bodyRenderers;
    private ShadowCastingMode[] originalShadowModes;
    private bool thirdPerson;
    private bool ready;

    private void Start()
    {
        if (firstPersonCamera == null ||
            thirdPersonCamera == null ||
            characterVisual == null ||
            interactor == null)
        {
            Debug.LogError(
                $"[{name}] Remplissez les quatre champs de CameraViewToggle.",
                this
            );
            enabled = false;
            return;
        }

        bodyRenderers =
            characterVisual.GetComponentsInChildren<Renderer>(true);

        originalShadowModes =
            new ShadowCastingMode[bodyRenderers.Length];

        for (int i = 0; i < bodyRenderers.Length; i++)
        {
            originalShadowModes[i] =
                bodyRenderers[i].shadowCastingMode;
        }

        ready = true;
        ApplyView();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            thirdPerson = !thirdPerson;
            ApplyView();
        }
    }

    private void ApplyView()
    {
        firstPersonCamera.enabled = !thirdPerson;
        thirdPersonCamera.enabled = thirdPerson;

        // Les interactions se font à la première personne.
        interactor.enabled = !thirdPerson;

        for (int i = 0; i < bodyRenderers.Length; i++)
        {
            bodyRenderers[i].shadowCastingMode = thirdPerson
                ? originalShadowModes[i]
                : ShadowCastingMode.ShadowsOnly;
        }
    }

    private void OnDisable()
    {
        if (!ready) return;

        for (int i = 0; i < bodyRenderers.Length; i++)
        {
            if (bodyRenderers[i] != null)
                bodyRenderers[i].shadowCastingMode =
                    originalShadowModes[i];
        }
    }
}