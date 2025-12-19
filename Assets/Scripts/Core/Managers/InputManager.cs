using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static bool MousePressedThisFrame => Mouse.current.leftButton.wasPressedThisFrame;
    public static bool MouseReleasedThisFrame => Mouse.current.leftButton.wasReleasedThisFrame;

    public static bool MouseScrolling => Input.mouseScrollDelta.magnitude > 0.0f;

    private static bool _leftmouseDown = false;

    public static bool LeftmouseDown => _leftmouseDown;

    private static Vector2 _mouseDirection;
    public static Vector2 MouseDirection => _mouseDirection;
    private static Vector2 _oldMousePos;

    void Awake()
    {
        _oldMousePos = _oldMousePos = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        var currentMousePos = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
        _mouseDirection = currentMousePos - _oldMousePos;
        _oldMousePos = currentMousePos;

        if (MousePressedThisFrame)
            _leftmouseDown = true;

        if (MouseReleasedThisFrame)
            _leftmouseDown = false;

    }
}
