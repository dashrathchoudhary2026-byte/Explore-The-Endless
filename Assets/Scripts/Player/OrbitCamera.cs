using UnityEngine;
using UnityEngine.InputSystem;

public class OrbitCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 5f;
    public float height = 1.5f;
    public float sensitivity = 3f;
    public bool showInputDebug = true;
    private float yaw;
    private float pitch = 15f;
    private Vector2 mouseDelta;

    void Start()
    {
        LockCursor();
    }

    void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void ReleaseCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void OnApplicationFocus(bool focused)
    {
        if (!focused) ReleaseCursor();
    }

    void OnDisable() => ReleaseCursor();

    void LateUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ReleaseCursor();
            return;
        }
        if (!Application.isFocused) return;
        if (Cursor.lockState != CursorLockMode.Locked && Input.GetMouseButtonDown(0))
            LockCursor();
        if (target == null) return;
        mouseDelta = Mouse.current != null ? Mouse.current.delta.ReadValue() : Vector2.zero;
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 look = Mouse.current != null
                ? mouseDelta * (sensitivity * 0.05f)
                : new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * sensitivity;
            yaw += look.x;
            pitch = Mathf.Clamp(pitch - look.y, -25f, 65f);
        }
        // Keyboard fallback also helps verify that the camera can rotate.
        yaw += ((Input.GetKey(KeyCode.RightArrow) ? 1f : 0f) -
                (Input.GetKey(KeyCode.LeftArrow) ? 1f : 0f)) * 90f * Time.deltaTime;
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focus = target.position + Vector3.up * height;
        transform.SetPositionAndRotation(focus - rotation * Vector3.forward * distance, rotation);
    }

    void OnGUI()
    {
        if (!showInputDebug) return;
        GUI.Box(new Rect(Screen.width - 270, 12, 258, 58), "");
        GUI.Label(new Rect(Screen.width - 260, 18, 248, 22),
            $"Focus: {Application.isFocused}  Lock: {Cursor.lockState}");
        GUI.Label(new Rect(Screen.width - 260, 40, 248, 22),
            $"Mouse delta: {mouseDelta.x:0.0}, {mouseDelta.y:0.0}");
    }
}
