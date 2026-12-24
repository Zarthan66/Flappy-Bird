using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class FreeFlyPlayer : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float verticalSpeed = 8f;
    [SerializeField] private float mouseSensitivity = 0.1f;
    [SerializeField] private float sprintMultiplier = 2f;

    private CharacterController controller;
    private float pitch;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        Keyboard kb = Keyboard.current;
        Mouse mouse = Mouse.current;
        if (kb == null || mouse == null) return;

        // Look: body turns left/right, camera tilts up/down
        Vector2 look = mouse.delta.ReadValue() * mouseSensitivity;
        transform.Rotate(0f, look.x, 0f);
        pitch = Mathf.Clamp(pitch - look.y, -89f, 89f);
        cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        // Move: WASD stays level, Space goes up, Left Shift goes down
        float x = (kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f);
        float z = (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f);
        float y = (kb.spaceKey.isPressed ? 1f : 0f) - (kb.leftCtrlKey.isPressed ? 1f : 0f);
        float speedScale = kb.leftShiftKey.isPressed ? sprintMultiplier : 1f;

        Vector3 flat = (transform.right * x + transform.forward * z).normalized;
        Vector3 velocity = flat * moveSpeed + Vector3.up * (y * verticalSpeed);

        controller.Move(velocity * speedScale * Time.deltaTime);
    }
}