using System;
using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpecialUIFunctions : MonoBehaviour
{
    public TextMeshProUGUI MessageText;
    public AudioClip MessageSound;
    public AudioClip ScreenshotSound;
    public InputAction Screenshot;

    private void OnEnable()
    {
        Screenshot.performed += Screenshot_performed;
    }

    private void OnDisable()
    {
        Screenshot.performed -= Screenshot_performed;
    }

    public void Screenshot_performed(InputAction.CallbackContext obj)
    {
        TakeScreenshot();
    }
    public void TakeScreenshot()
    {
        if (!Directory.Exists("Screenshots"))
        {
            var newd = Directory.CreateDirectory("Screenshots");
            print($"Made new screenshots directory at {newd.FullName}");
        }
        ScreenCapture.CaptureScreenshot($"Screenshots/20MR-Screenshot-{DateTime.Now.ToString().Replace(":", "-")}.png");
        //ScreenCapture.CaptureScreenshot($"20MR-Screenshot.png");
        GetComponent<AudioSource>().PlayOneShot(ScreenshotSound);
        StartCoroutine(ShowPopup("Screenshot Saved."));
    }

    public IEnumerator ShowPopup(string message)
    {
        MessageText.text = "";
        MessageText.color = Color.white;
        GetComponent<AudioSource>().PlayOneShot(MessageSound);
        for (int i = 0; i <= message.Length; i++)
        {
            MessageText.text = message.Substring(0, i);
            yield return new WaitForSeconds(0.01f);
        }
        yield return new WaitForSeconds(2f);
        Color c = MessageText.color;
        for (float alpha = 1f; alpha >= 0; alpha -= 0.1f)
        {
            c.a = alpha;
            MessageText.color = c;
            yield return new WaitForSeconds(.1f);
        }
        MessageText.alpha = 1;
    }
}
