using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Tooltip("Player transform to follow. If empty, will attempt to find the object with tag 'Player'.")]
    public Transform player;

    [Tooltip("Fixed horizontal distance from the player.")]
    public float distance = 8f;

    [Tooltip("Fixed height above the player.")]
    public float height = 3f;

    [Tooltip("Mouse X rotation speed (degrees per second).")]
    public float rotationSpeed = 120f;

    [Tooltip("Smooth follow factor (0 = instant, higher = smoother).")]
    public float smoothSpeed = 10f;

    [Tooltip("If true, lock and hide the cursor while the game is focused.")]
    public bool lockCursor = true;

    float yaw = 0f;

    void Reset()
    {
        var found = GameObject.FindGameObjectWithTag("Player");
        if (found != null) player = found.transform;
    }

    void Awake()
    {
        if (player == null)
        {
            var found = GameObject.FindGameObjectWithTag("Player");
            if (found != null) player = found.transform;
        }
        if (lockCursor)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (!lockCursor) return;
        if (hasFocus)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void OnDisable()
    {
        // restore cursor when this component is disabled
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void LateUpdate()
    {
        if (player == null) return;

        float mx = Input.GetAxis("Mouse X");
        yaw += mx * rotationSpeed * Time.deltaTime;

        Vector3 localOffset = new Vector3(0f, height, -distance);
        Quaternion rot = Quaternion.Euler(0f, yaw, 0f);
        Vector3 desiredPos = player.position + rot * localOffset;

        transform.position = Vector3.Lerp(transform.position, desiredPos, 1f - Mathf.Exp(-smoothSpeed * Time.deltaTime));

        transform.LookAt(player.position + Vector3.up * 1f);
    }
}
