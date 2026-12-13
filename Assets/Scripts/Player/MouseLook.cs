using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [SerializeField] private Transform cameraPivot;     // the Camera (child of the player)
    [SerializeField] private float sensitivity = 2f;
    [SerializeField] private float maxPitch = 85f;

    private float pitch;

    private void Awake()
    {
        if (!RefCheck.Require(cameraPivot, this, nameof(cameraPivot))) { enabled = false; return; }
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        // Mouse delta is already a per-frame displacement: no Time.deltaTime here,
        // otherwise the look speed would change with the frame rate.
        float mx = Input.GetAxis("Mouse X") * sensitivity;
        float my = Input.GetAxis("Mouse Y") * sensitivity;

        transform.Rotate(0f, mx, 0f);
        pitch = Mathf.Clamp(pitch - my, -maxPitch, maxPitch);
        cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}
