using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float slowRunSpeed = 3f;
    public float fastRunSpeed = 6f;
    public float turnSpeed = 720f;
    public float gravity = -20f;

    CharacterController controller;
    Animator animator;
    float verticalVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        animator.applyRootMotion = false; // the script moves the character
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        Mouse mouse = Mouse.current;
        if (kb == null) return;

        // Are we punching, or blending into a punch?
        bool Punching = animator.GetCurrentAnimatorStateInfo(0).IsTag("Punch")
                     || animator.GetNextAnimatorStateInfo(0).IsTag("Punch");

        if (!Punching && mouse != null && mouse.leftButton.wasPressedThisFrame)
        {
            animator.SetTrigger("Punch");
            Punching = true;
        }

        // Read WASD
        float x = 0f, z = 0f;
        if (kb.aKey.isPressed) x -= 1f;
        if (kb.dKey.isPressed) x += 1f;
        if (kb.sKey.isPressed) z -= 1f;
        if (kb.wKey.isPressed) z += 1f;

        Vector3 direction = new Vector3(x, 0f, z).normalized;
        if (Punching) direction = Vector3.zero; // stand still while punching

        // Move relative to where the camera faces
        if (Camera.main != null)
            direction = Quaternion.Euler(0f, Camera.main.transform.eulerAngles.y, 0f) * direction;

        float speed = 0f;
        if (direction != Vector3.zero)
        {
            speed = kb.leftShiftKey.isPressed ? fastRunSpeed : slowRunSpeed;
            Quaternion target = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, target, turnSpeed * Time.deltaTime);
        }

        // Gravity
        if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = direction * speed + Vector3.up * verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        // Blend between idle, slow run and fast run
        animator.SetFloat("Speed", speed, 0.1f, Time.deltaTime);
    }
}
