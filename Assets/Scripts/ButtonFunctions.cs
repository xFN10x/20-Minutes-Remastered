using System.Collections;
using TMPro;
using UnityEngine;

public class ButtonFunctions : MonoBehaviour
{
    public TextMeshProUGUI Text;
    public float Transparency;

    private CanvasGroup MainGroup;

    void Update()
    {
        //Color c = Text.color;
        //c.a = Transparency;
        //Color c2 = ButtonImage.color;
        //c2.a = Transparency;

        //Text.color = c;
        //ButtonImage.color = c2;

        MainGroup.alpha = Transparency;
    }

    public IEnumerator Fade()
    {
        for (float alpha = 0f; alpha >= 1f; alpha += 0.1f)
        {
            Transparency = alpha;
            yield return new WaitForSeconds(.05f);
        }
    }
}
