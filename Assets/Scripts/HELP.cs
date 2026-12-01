using UnityEngine;
using UnityEngine.InputSystem;

public class HELP : MonoBehaviour
{
    public GameObject Camera;

    private InputAction CameraAcion;
    private InputAction MoveAction;
    private Quaternion Rotation;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Rotation = gameObject.transform.rotation;
        CameraAcion = GetComponent<PlayerInput>().actions.FindAction("Look");
        MoveAction = GetComponent<PlayerInput>().actions.FindAction("Move");

    }
    private void ForceCrash()
    {

    }

    void Update()
    {
        print(CameraAcion.ReadValue<Vector2>() + MoveAction.ReadValue<Vector2>());
        gameObject.transform.localEulerAngles += new Vector3(0, CameraAcion.ReadValue<Vector2>().x * Time.deltaTime * 3, 0);
        Camera.gameObject.transform.localEulerAngles += new Vector3(CameraAcion.ReadValue<Vector2>().y * Time.deltaTime * -3, 0, 0);
        gameObject.transform.position += gameObject.transform.forward * 2 * MoveAction.ReadValue<Vector2>().y * Time.deltaTime;
    }
}