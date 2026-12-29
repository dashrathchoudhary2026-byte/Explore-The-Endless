using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonController : MonoBehaviour
{
    public Transform cameraTransform;
    public float walkSpeed = 4f;
    public float sprintSpeed = 7f;
    public float jumpHeight = 1.2f;
    public float gravity = -20f;
    private CharacterController controller;
    private float verticalSpeed;

    void Awake() => controller = GetComponent<CharacterController>();

    void Update()
    {
        if (cameraTransform == null) return;
        Vector3 forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
        Vector3 right = Vector3.Cross(Vector3.up, forward);
        Vector3 direction = forward * Input.GetAxisRaw("Vertical") + right * Input.GetAxisRaw("Horizontal");
        direction = Vector3.ClampMagnitude(direction, 1f);
      if (Input.GetMouseButtonDown(0))
{
    Ray ray = cameraTransform.GetComponent<Camera>()
        .ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

    if (Physics.Raycast(ray, out RaycastHit hit, 20f))
    {
        Vector3 targetDirection = hit.point - transform.position;
        targetDirection.y = 0;

        if (targetDirection.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(targetDirection);
    }
}
else if (direction.sqrMagnitude > 0.01f)
{
    transform.rotation = Quaternion.LookRotation(direction);
}
        if (controller.isGrounded && verticalSpeed < 0f) verticalSpeed = -2f;
        if (controller.isGrounded && Input.GetKeyDown(KeyCode.Space))
            verticalSpeed = Mathf.Sqrt(jumpHeight * -2f * gravity);
        verticalSpeed += gravity * Time.deltaTime;
        float speed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;
        controller.Move((direction * speed + Vector3.up * verticalSpeed) * Time.deltaTime);
    }
}
