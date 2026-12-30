using UnityEngine;

public class DesktopLook : MonoBehaviour
{
    public Transform cameraPivot;

    public float sensitivity = 2f;

    public float minPitch = -75f;
    public float maxPitch = 75f;

    private float pitch;

    void Start()
    {
        if (cameraPivot == null && Camera.main != null)
            cameraPivot = Camera.main.transform;

        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (cameraPivot == null)
            return;

        float yaw = Input.GetAxis("Mouse X") * sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity;

        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        transform.Rotate(Vector3.up * yaw);

        cameraPivot.localRotation =
            Quaternion.Euler(pitch, 0f, 0f);
    }
}
