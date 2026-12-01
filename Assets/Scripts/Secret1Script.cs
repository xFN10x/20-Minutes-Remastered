using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Secret1Script : MonoBehaviour
{
    public InputAction Any;

    public float Timer;
    public AudioClip Title8bit;
    public AudioSource MainSource;
    public SpecialUIFunctions UIFunctions;
    public List<string> CurrentInputs;
    public List<string> PossibleKomboKeyboard;
    public List<string> PossibleKomboGamepad;
    public bool Bit;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        Bit = false;
    }
    void OnEnable()
    {
        Any.Enable();
        Any.AddBinding("<Gamepad>/*");
        Any.AddBinding("<Keyboard>/*");
        Any.performed += OnAnyButtonPressed;
    }

    // Update is called once per frame
    void OnDisable()
    {
        Any.Disable();
        Any.performed -= OnAnyButtonPressed;
    }
    private bool CheckMatch(List<string> l1, List<string> l2)
    {
        if (l1 == null && l2 == null)
        {
            print("duo null");
            return true;
        }
        else if (l1 == null || l2 == null)
        {
            print("uno est null");
            return false;
        }
        if (l1.Count != l2.Count) return false;
        for (int i = 0; i < l1.Count; i++)
        {
            if (l1[i] != l2[i]) return false;
        }
        return true;
    }


    private void Update()
    {
        if (Timer > 0)
        {
            Timer -= Time.deltaTime;
        }
        else
        {
            CurrentInputs.Clear();
        }
        if (!Bit)
        {
            if (CheckMatch(CurrentInputs, PossibleKomboGamepad) || CheckMatch(CurrentInputs, PossibleKomboKeyboard))
            {
                Bit = true;
                MainSource.Stop();
                MainSource.PlayOneShot(Title8bit);

                PlayerPrefs.SetInt("8BitEasterEggEnabled", 1);
            }
        }

    }

    private void OnAnyButtonPressed(InputAction.CallbackContext context)
    {
        if (context.control.name == "anyKey") { return; }
        Timer = 3f;
        if (context.valueType == typeof(Vector2))
        {
            CurrentInputs.Add(context.control.name + context.ReadValue<Vector2>());
            Debug.Log(context.control.name + context.ReadValue<Vector2>());
        }
        else
        {
            Debug.Log(context.control.name);
            CurrentInputs.Add(context.control.name);
        }
    }
}
