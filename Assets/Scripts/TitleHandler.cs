using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TitleHandler : MonoBehaviour
{
    public GameObject MainCamera;

    public GameObject ColorPickerMenu;

    public SpriteRenderer Fade;
    public GameObject FadeGO;
    public Vector2 Root;
    public SpecialUIFunctions UIFunctions;
    public AudioClip ErrorSound;

    public TMP_Dropdown ResolutionDropdown;
    public TMP_Dropdown FullscreenDropdown;
    public TMP_Dropdown QualityDropdown;

    public GameObject AllUI;

    public Slider R;
    public Slider G;
    public Slider B;
    public SpriteRenderer ColourPreview;

    public GameObject[] Menus;
    public int PlayingScene;

    private GameObject ShownMenu;
    private Resolution[] Resolutions;
    private List<string> ResolutionOptions;

    private int NativeWidth;
    private int NativeHeight;

    private List<int> ResWidths;
    private List<int> ResHeights;
    private List<RefreshRate> ResHertz;

    private Color CurrentColour;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (GameObject menu in Menus)
        {
            menu.GetComponent<RectTransform>().localPosition = new Vector3(1423.5f, -237f, 0);
        }

        ResHeights = new List<int>();
        ResWidths = new List<int>();
        ResHertz = new List<RefreshRate>();

        NativeHeight = Display.main.systemHeight;
        NativeWidth = Display.main.systemWidth;

        ResolutionOptions = new List<string>();
        QualityDropdown.AddOptions(QualitySettings.names.ToList<string>());

        FadeGO.SetActive(true);
        Resolutions = Screen.resolutions;

        foreach (var res in Resolutions)
        {
            ResolutionOptions.Add($"{res.width}x{res.height} @ {res.refreshRateRatio}hz");

            ResWidths.Add(res.width);
            ResHeights.Add(res.height);
            ResHertz.Add(res.refreshRateRatio);
        }
        ResolutionDropdown.AddOptions(ResolutionOptions);

        if (PlayerPrefs.GetInt("HasSavedSettings", 0) == 1)
        {
            SetToSavedSettings();
        }
        else
        {
            SetToDefaultSettings();
        }

        StartCoroutine(Begin());
    }

    public void StartGame()
    {
        StartCoroutine(GameStarting());
    }
    IEnumerator GameStarting()
    {
        Fade.color = Color.black;
        FadeGO.SetActive(true);
        GetComponent<AudioSource>().Stop();
        yield return new WaitForSeconds(2f);
        PlayerPrefs.Save();
        SceneManager.LoadSceneAsync(PlayingScene);
    }
    IEnumerator Begin()
    {
        FadeGO.SetActive(true);
        yield return new WaitForSeconds(2f);
        Color c = Fade.color;
        for (float alpha = 1f; alpha >= 0; alpha -= 0.1f)
        {
            c.a = alpha;
            Fade.color = c;
            yield return new WaitForSeconds(.1f);
        }
        GetComponent<AudioSource>().Play();
        ShowMenu(0);
        FadeGO.SetActive(false);
    }


    public void PickColour()
    {
        ColorPickerMenu.GetComponent<CanvasGroup>().interactable = true;
        ShownMenu.GetComponent<CanvasGroup>().interactable = false;
        LeanTween.move(AllUI.GetComponent<RectTransform>(), new Vector2(576.5f, -1190f), 1f).setEase(LeanTweenType.easeOutExpo);
    }
    public void StopPickColour()
    {
        ColorPickerMenu.GetComponent<CanvasGroup>().interactable = false;
        ShownMenu.GetComponent<CanvasGroup>().interactable = true;
        LeanTween.move(AllUI.GetComponent<RectTransform>(), Root, 1f).setEase(LeanTweenType.easeOutExpo);
    }

    // Update is called once per frame
    void Update()
    {
        CurrentColour = new Color(R.value / 255, G.value / 255, B.value / 255);
        ColourPreview.color = CurrentColour;
    }
    public void HELP()
    {
        SceneManager.LoadScene(3);
    }
    public void ShowMenu(int Menu)
    {
        if (Menus.ElementAtOrDefault(Menu) != null)
        {
            GameObject CurrentMenu = Menus[Menu];
            CanvasGroup CurrentMenugroup = CurrentMenu.GetComponent<CanvasGroup>();
            //Debug.Log(CurrentMenu.name);

            if (ShownMenu != null) LeanTween.cancel(ShownMenu);
            CurrentMenugroup.interactable = true;
            if (ShownMenu != null)
            {
                ShownMenu.GetComponent<CanvasGroup>().interactable = false;
                LeanTween.move(ShownMenu.GetComponent<RectTransform>(), new Vector2(1423.5f, -225.5f), 1).setEase(LeanTweenType.linear);
            }
            ShownMenu = CurrentMenu;
            LeanTween.move(CurrentMenu.GetComponent<RectTransform>(), new Vector2(-576.5f, -225.5f), 1).setEase(LeanTweenType.easeOutExpo).setId(3, 3);
        }
        else
        {
            GetComponent<AudioSource>().PlayOneShot(ErrorSound);
            Debug.LogError(string.Concat("Menu does not exist! ", Menu.ToString()));
        }
    }

    public void ApplyCurrentSettings()
    {
        ApplySettings(ResWidths[ResolutionDropdown.value], ResHeights[ResolutionDropdown.value], ResHertz[ResolutionDropdown.value], ConvertFullscreenNameToEnum(FullscreenDropdown.value), QualityDropdown.value, CurrentColour);
    }
    public void ApplySettings(int ResWidth, int ResHeight, RefreshRate refreshRate, FullScreenMode SelectedFullscreenMode, int GraphicQualityIndex, Color BGColourSP)
    {
        Screen.SetResolution(ResWidth, ResHeight, SelectedFullscreenMode, refreshRate);
        Debug.Log($".SetResolution() was called, with resolution {ResWidth}x{ResHeight} @{refreshRate}, with fullscreen type {SelectedFullscreenMode}");

        QualitySettings.SetQualityLevel(GraphicQualityIndex, false);

        string ConvertedString = $"{ResWidth}x{ResHeight} @ {refreshRate}hz";
        ResolutionDropdown.SetValueWithoutNotify(ResolutionOptions.IndexOf(ConvertedString));
        FullscreenDropdown.SetValueWithoutNotify(ConvertFullscreenEnumToName(SelectedFullscreenMode));
        QualityDropdown.SetValueWithoutNotify(GraphicQualityIndex);

        MainCamera.GetComponent<Camera>().backgroundColor = BGColourSP;

        R.value = BGColourSP.r * 255;
        G.value = BGColourSP.g * 255;
        B.value = BGColourSP.b * 255;

        Debug.Log($"Set BG Colour to unconverted RGB {BGColourSP.r},{BGColourSP.g},{BGColourSP.b}. Converted {BGColourSP.r * 255},{BGColourSP.g * 255},{BGColourSP.b * 255}");
        StartCoroutine(UIFunctions.ShowPopup("Settings applied."));

        PlayerPrefs.SetInt("ResWidth", ResWidth);
        PlayerPrefs.SetInt("ResHeight", ResHeight);
        PlayerPrefs.SetInt("RefreshRateIndex", ResHertz.IndexOf(refreshRate));
        PlayerPrefs.SetInt("FSMode", ConvertFullscreenEnumToName(SelectedFullscreenMode));

        PlayerPrefs.SetInt("QIndex", GraphicQualityIndex);

        PlayerPrefs.SetFloat("BGR", BGColourSP.r);
        PlayerPrefs.SetFloat("BGG", BGColourSP.g);
        PlayerPrefs.SetFloat("BGB", BGColourSP.b);

        PlayerPrefs.SetInt("HasSavedSettings", 1);
    }
    public void SetToSavedSettings()
    {
        int RW = PlayerPrefs.GetInt("ResWidth");
        int RH = PlayerPrefs.GetInt("ResHeight");
        RefreshRate RR = ResHertz[PlayerPrefs.GetInt("RefreshRateIndex")];
        FullScreenMode FSM = ConvertFullscreenNameToEnum(PlayerPrefs.GetInt("FSMode"));
        int QQI = PlayerPrefs.GetInt("QIndex");
        Color BGC = new Color(PlayerPrefs.GetFloat("BGR"), PlayerPrefs.GetFloat("BGG"), PlayerPrefs.GetFloat("BGB"));

        ApplySettings(RW, RH, RR, FSM, QQI, BGC);
    }
    public void SetToDefaultSettings()
    {
        ApplySettings(NativeWidth, NativeHeight, Screen.currentResolution.refreshRateRatio, FullScreenMode.ExclusiveFullScreen, QualitySettings.GetQualityLevel(), new Color(89f / 255f, 89f / 255f, 89f / 255f));
    }

    public FullScreenMode ConvertFullscreenNameToEnum(int unconvertedValue)
    {
        FullScreenMode ToReturn;
        if (unconvertedValue == 0)
        {
            ToReturn = FullScreenMode.ExclusiveFullScreen;
        }
        else if (unconvertedValue == 1)
        {
            ToReturn = FullScreenMode.FullScreenWindow;
        }
        else
        {
            ToReturn = FullScreenMode.Windowed;
        }
        return ToReturn;
    }

    public int ConvertFullscreenEnumToName(FullScreenMode unconvertedValue)
    {
        int ToReturn;
        if (unconvertedValue == FullScreenMode.ExclusiveFullScreen)
        {
            ToReturn = 0;
        }
        else if (unconvertedValue == FullScreenMode.FullScreenWindow)
        {
            ToReturn = 1;
        }
        else
        {
            ToReturn = 2;
        }
        return ToReturn;
    }
    public void ExitStart()
    {
        StartCoroutine(Exit());
    }
    IEnumerator Exit()
    {

        FadeGO.SetActive(true);
        GetComponent<AudioSource>().Stop();
        PlayerPrefs.Save();
        Fade.color = Color.black;
        yield return new WaitForSeconds(2f);
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
