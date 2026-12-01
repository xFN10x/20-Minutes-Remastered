using UnityEngine;
using UnityEngine.InputSystem;

public class VinnetteHandler : MonoBehaviour
{
    public Camera MainCamera;
    private InputAction Action;
    private Vector3 pos;
    private void Start()
    {
        Action = GetComponent<PlayerInput>().actions.FindAction("Point");
    }
    void Update()
    {
        pos = GetComponent<Transform>().position;
        pos = MainCamera.ScreenToWorldPoint(Action.ReadValue<Vector2>());
        pos.z = 27;
        GetComponent<Transform>().position = pos;
    }
}
