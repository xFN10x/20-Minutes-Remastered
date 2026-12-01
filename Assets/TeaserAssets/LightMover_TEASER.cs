using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class LightMover_TEASER : MonoBehaviour
{
    public AudioClip DoorOpen;
    public TextMeshProUGUI AlarmText;
    public AudioClip Steping;
    public AudioClip MovingSound;
    public AudioClip TooTiredToNameThings;
    public AudioClip ButtonClick;
    //public InputAction StartCutsceneInput;
    public AudioClip Buzz;
    public AudioClip FlashlightOnSound1;
    public AudioClip FlashlightOnSound2;

    private InputAction CameraAcion;
    public bool IsOn;
    public bool PluggedIn;
    private bool Started;
    private InputActionAsset actions;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Started = false;
        PluggedIn = false;
        gameObject.transform.LeanSetPosZ(-50);
        actions = GetComponent<PlayerInput>().actions;
        Cursor.lockState = CursorLockMode.Locked;
        CameraAcion = actions.FindAction("Look");
    }

    IEnumerator TurnOn()
    {
        IsOn = true;
        GetComponent<AudioSource>().PlayOneShot(FlashlightOnSound1);
        yield return new WaitForSeconds(0.1f);
        GetComponent<Light>().enabled = true;
        GetComponent<AudioSource>().PlayOneShot(FlashlightOnSound2);
        GetComponent<AudioSource>().Play();
    }
    IEnumerator TurnOff()
    {
        IsOn = false;
        GetComponent<AudioSource>().PlayOneShot(FlashlightOnSound2);
        yield return new WaitForSeconds(0.1f);
        GetComponent<AudioSource>().PlayOneShot(FlashlightOnSound1);
        GetComponent<Light>().enabled = false;
        GetComponent<AudioSource>().Stop();
    }
    private void OnEnable()
    {
        actions = GetComponent<PlayerInput>().actions;
        actions.FindAction("Interact").performed += (InputAction.CallbackContext _) =>
        {
            if (!Started)

                StartCoroutine(StartCutscene());
        };
        actions.FindAction("Crouch").performed += (InputAction.CallbackContext _) =>
        {
            if (Started && !PluggedIn)

                StartCoroutine(Cutscene2());
            else if (Started && PluggedIn)
                StartCoroutine(Ending());
        };

        actions.FindAction("Attack").performed += (InputAction.CallbackContext _) =>
        {
            if (IsOn) StartCoroutine(TurnOff());
            else StartCoroutine(TurnOn());
        };
    }

    IEnumerator StartCutscene()
    {
        Started = true;
        print("starting");
        GetComponent<AudioSource>().PlayOneShot(DoorOpen);
        yield return new WaitForSeconds(5f);
        GetComponent<AudioSource>().PlayOneShot(Steping);
        LeanTween.moveZ(gameObject, -5, 7.6f).setEaseInOutCubic();
    }

    IEnumerator Cutscene2()
    {
        PluggedIn = true;
        print("2nd part");
        GetComponent<AudioSource>().PlayOneShot(MovingSound);
        LeanTween.moveY(gameObject, -2, 1.5f);
        yield return new WaitForSeconds(1.7f);
        GetComponent<AudioSource>().PlayOneShot(TooTiredToNameThings);
        yield return new WaitForSeconds(2f);
        AlarmText.text = "00:00";
        AlarmText.enabled = true;
        yield return new WaitForSeconds(2f);
        GetComponent<AudioSource>().PlayOneShot(MovingSound);
        LeanTween.moveY(gameObject, 2, 1.5f);
        yield return new WaitForSeconds(1.7f);

    }
    IEnumerator Ending()
    {
        float ButtonSpace = 0.4f;
        GetComponent<AudioSource>().PlayOneShot(ButtonClick);
        AlarmText.text = "01:00";
        yield return new WaitForSeconds(ButtonSpace);
        GetComponent<AudioSource>().PlayOneShot(ButtonClick);
        AlarmText.text = "02:00";
        yield return new WaitForSeconds(ButtonSpace);
        GetComponent<AudioSource>().PlayOneShot(ButtonClick);
        AlarmText.text = "03:00";
        yield return new WaitForSeconds(ButtonSpace);
        GetComponent<AudioSource>().PlayOneShot(ButtonClick);
        AlarmText.text = "04:00";
        yield return new WaitForSeconds(ButtonSpace);
        GetComponent<AudioSource>().PlayOneShot(ButtonClick);
        AlarmText.text = "05:00";
        yield return new WaitForSeconds(ButtonSpace);
        GetComponent<AudioSource>().PlayOneShot(ButtonClick);
        AlarmText.text = "06:00";
        yield return new WaitForSeconds(ButtonSpace);
        GetComponent<AudioSource>().PlayOneShot(ButtonClick);
        AlarmText.text = "07:00";
        yield return new WaitForSeconds(ButtonSpace);
        GetComponent<AudioSource>().PlayOneShot(ButtonClick);
        AlarmText.text = "08:00";
        yield return new WaitForSeconds(ButtonSpace); GetComponent<AudioSource>().PlayOneShot(ButtonClick);
        AlarmText.text = "09:00";
        yield return new WaitForSeconds(ButtonSpace);
        GetComponent<AudioSource>().PlayOneShot(ButtonClick);
        AlarmText.text = "10:00";
        yield return new WaitForSeconds(ButtonSpace);
        GetComponent<AudioSource>().PlayOneShot(ButtonClick);
        AlarmText.text = "11:00";
        yield return new WaitForSeconds(ButtonSpace);
        GetComponent<AudioSource>().PlayOneShot(ButtonClick);
        AlarmText.text = "12:00";
        yield return new WaitForSeconds(ButtonSpace);
        GetComponent<AudioSource>().PlayOneShot(ButtonClick);
        AlarmText.text = "13:00";
        yield return new WaitForSeconds(ButtonSpace);
        GetComponent<AudioSource>().PlayOneShot(ButtonClick);
        AlarmText.text = "14:00";
        yield return new WaitForSeconds(ButtonSpace);
        GetComponent<AudioSource>().PlayOneShot(ButtonClick);
        AlarmText.text = "15:00";
        yield return new WaitForSeconds(ButtonSpace);
        GetComponent<AudioSource>().PlayOneShot(ButtonClick);
        AlarmText.text = "16:00";
        yield return new WaitForSeconds(ButtonSpace);
        GetComponent<AudioSource>().PlayOneShot(ButtonClick);
        AlarmText.text = "17:00";
        yield return new WaitForSeconds(ButtonSpace);
        GetComponent<AudioSource>().PlayOneShot(ButtonClick);
        AlarmText.text = "18:00";
        yield return new WaitForSeconds(ButtonSpace + 0.8f);
        GetComponent<AudioSource>().PlayOneShot(ButtonClick);
        AlarmText.text = "19:00";
        yield return new WaitForSeconds(ButtonSpace + 1.3f);
        GetComponent<AudioSource>().PlayOneShot(ButtonClick);
        AlarmText.text = "20:00";
    }
    // Update is called once per frame
    void Update()
    {
        //print(CameraAcion.ReadValue<Vector2>());
        gameObject.transform.localEulerAngles += new Vector3(CameraAcion.ReadValue<Vector2>().y * Time.deltaTime * -3, CameraAcion.ReadValue<Vector2>().x * Time.deltaTime * 3, 0);
    }
}
