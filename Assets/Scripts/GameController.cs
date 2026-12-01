using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    public void DebugEnding()
    {
        InterTime = 10f;
    }
    public void DebugLog()
    {
        Task Skibidi = new Task
        {
            TaskName = "Test",
            TaskTime = 300f,
            SpFunction = SpecialFunction.PassTime
        };

        StartTask(Skibidi);

        Task Skibidi1 = new Task();

        Skibidi1.TaskName = "Test";
        Skibidi1.TaskTime = 10f;
        Skibidi1.SpFunction = SpecialFunction.PassTime;

        StartTask(Skibidi1);

        AddLogEntry("test man... eating breakfast with nuts....");
    }

    public LogGUIScript LogGUIScript;

    public float OilSpeed;

    public AudioClip[] RandomPlayableSongs;
    public float TimeBeforeNextTick;
    public bool CountTicks;
    public float CrunchTimeStart;
    public float CrunchTimeMusicDeadline;
    public AudioClip CrunchTimeMusic;

    public AudioClip TimerTick;
    public AudioClip EndTime;

    public AudioClip ErrorSound;
    public AudioClip TaskSound;
    public AudioClip TaskDoneSound;
    public AudioClip TaskFailSound;

    public AudioClip ButtonClickSound;

    public AudioClip YouDontHaveTheRightOYouDontHaveTheRight;

    public AudioSource MusicSource;

    public bool Paused;
    public float InterTime;
    public int IntTime;
    public TextMeshProUGUI Timer;

    public Color BGColour;
    public Camera MainCamera;
    public GameObject Fade;

    public GameObject MenuButtonPrefab;
    public GameObject MainCanvas;
    public Vector2[] MenuButtonSpots;

    public MenuJSON[] Menus;
    public List<GameObject> CurrentMenuButtons;

    public Button PassTimeCancel;
    public GameObject PassTimeParent;
    public Button PassTimeApply;
    public TMP_InputField PassTimeInput;

    public TextMeshPro[] TaskObjects;
    public string[] TaskEmptyStrings;
    public List<Task> RunningTasks;

    public Button LogUpButton;
    public Button LogDownButton;
    public TextMeshProUGUI CurrentLogNumber;
    public TextMeshProUGUI LogText;
    public List<string> LogEntries;
    public int CurrentLog;

    public AudioClip LogSound;


    private AudioSource Source;
    private int Last;
    private bool CrunchTimeMusicStarted;

    [Serializable]
    public class MenuJSON
    {
        public string[] ButtonText;

        public ButtonData[] ButtonData;
    }
    [Serializable]
    public class ButtonData
    {
        public ButtonTypes Type;

        public Task TaskToStart;

        public SpecialFunction SPFunction;

        public int Menu;
    }
    [Serializable]
    public class Task
    {
        public string TaskName;
        public float TaskTime;

        public bool Completed;
        public SpecialFunction SpFunction;


        public void ReduceTaskTimeBy(float Seconds)
        {
            TaskTime -= Seconds;
            if (TaskTime <= 0f)
            {
                Completed = true;
            }
        }
    }

    [Serializable]
    public enum ButtonTypes
    {
        SubMenu,
        StartTask,
        DoSpecialFunction
    }

    private bool CrunchTimeMusicStopped;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CrunchTimeMusicStarted = false;
        Last = IntTime;
        CrunchTimeMusicStopped = false;
        Source = GetComponent<AudioSource>();


        LogUpButton.onClick.AddListener(() =>
        {
            if (CurrentLog - 1 < 0)
            {
                Source.PlayOneShot(YouDontHaveTheRightOYouDontHaveTheRight);
            }
            else
            {
                CurrentLog -= 1;
                Source.PlayOneShot(ButtonClickSound);
            }
        });
        LogDownButton.onClick.AddListener(() =>
        {
            if (CurrentLog + 1 > (LogEntries.Count - 1))
            {
                Source.PlayOneShot(YouDontHaveTheRightOYouDontHaveTheRight);
            }
            else
            {
                CurrentLog += 1;
                Source.PlayOneShot(ButtonClickSound);
            }
        });


        AddLogEntry("Welcome to 20 Minutes Ealry Access");

        CurrentMenuButtons = new List<GameObject>();
        Paused = true;
        BGColour = new Color(PlayerPrefs.GetFloat("BGR"), PlayerPrefs.GetFloat("BGG"), PlayerPrefs.GetFloat("BGB"));
        Fade.SetActive(true);

        CountTicks = true;

        Color ConvertedColour = Color.Lerp(BGColour, Color.white, 0.7f);
        RenderSettings.ambientSkyColor = ConvertedColour;
        RenderSettings.ambientIntensity = -0.4f;
        MainCamera.backgroundColor = BGColour;

        ShowMenu(Menus[0]);
        StartCoroutine(FadeIn(Fade.GetComponent<SpriteRenderer>()));
    }

    public void AddLogEntry(string Entry)
    {
        LogGUIScript.NewLogAdded();
        GetComponent<AudioSource>().PlayOneShot(LogSound);
        LogEntries.Add(Entry);

        CurrentLog = (LogEntries.Count - 1);
    }

    IEnumerator FadeIn(SpriteRenderer FadeSR)
    {
        yield return new WaitForSeconds(2f);
        Color c = FadeSR.color;
        for (float alpha = 1f; alpha >= 0; alpha -= 0.1f)
        {
            c.a = alpha;
            FadeSR.color = c;
            yield return new WaitForSeconds(.1f);
        }
        Paused = false;
        FadeSR.gameObject.SetActive(false);
        yield break;
    }
    IEnumerator FadeIn(CanvasGroup FadeSR)
    {
        //for (float alpha = 0f; alpha <= 1; alpha += 0.1f)
        //{
        FadeSR.alpha = 0f;
        yield return new WaitForSeconds(.1f);
        FadeSR.alpha = 0.1f;
        yield return new WaitForSeconds(.1f);
        FadeSR.alpha = 0.2f;
        yield return new WaitForSeconds(.1f);
        FadeSR.alpha = 0.3f;
        yield return new WaitForSeconds(.1f);
        FadeSR.alpha = 0.4f;
        yield return new WaitForSeconds(.1f);
        FadeSR.alpha = 0.5f;
        yield return new WaitForSeconds(.1f);
        FadeSR.alpha = 0.6f;
        yield return new WaitForSeconds(.1f);
        FadeSR.alpha = 0.7f;
        yield return new WaitForSeconds(.1f);
        FadeSR.alpha = 0.8f;
        yield return new WaitForSeconds(.1f);
        FadeSR.alpha = 0.9f;
        yield return new WaitForSeconds(.1f);
        FadeSR.alpha = 1f;
        yield break;
        //}
    }
    IEnumerator PlayNewSong()
    {
        AudioClip SongToPlay = (AudioClip)RandomPlayableSongs.GetValue(UnityEngine.Random.Range(0, RandomPlayableSongs.Length));
        MusicSource.PlayOneShot(SongToPlay);
        yield return new WaitUntil(() => !MusicSource.isPlaying);
        TimeBeforeNextTick = UnityEngine.Random.Range(60f, 160f);
        CountTicks = true;
    }

    public void ShowMenuFromIndex(int Index)
    {
        ShowMenu(Menus[Index]);
    }

    public void ShowMenu(MenuJSON menu)
    {
        StopCoroutine(FadeIn(MainCanvas.GetComponent<CanvasGroup>()));
        MainCanvas.GetComponent<CanvasGroup>().alpha = 1f;
        foreach (GameObject i in CurrentMenuButtons)
        {
            Destroy(i);
        }
        CurrentMenuButtons.Clear();

        if (menu == null)
        {
            Debug.LogError("Menu is null");
        }

        for (int i = 0; i < menu.ButtonText.Length; i++)
        {
            GameObject Button1 = Instantiate<GameObject>(MenuButtonPrefab);
            Button1.GetComponent<RectTransform>().SetParent(MainCanvas.transform);

            Button1.GetComponent<RectTransform>().localScale = new Vector3(1, 1, 1);
            Button1.GetComponent<RectTransform>().localPosition = MenuButtonSpots[i];
            foreach (var child in Button1.GetComponentsInChildren<TextMeshProUGUI>())
            {
                child.text = menu.ButtonText[i];
            }
            if (menu.ButtonData[i].Type == ButtonTypes.SubMenu)
            {
                int Data = menu.ButtonData[i].Menu;
                Button1.GetComponent<Button>().onClick.AddListener(() =>
                {
                    Source.PlayOneShot(ButtonClickSound);
                    try
                    {
                        ShowMenu(Menus[Convert.ToInt32(Data)]);
                    }
                    catch
                    {
                        GetComponent<AudioSource>().PlayOneShot(ErrorSound);
                        Debug.LogError($"Whoops! No menu {Data}!");
                    }

                });
            }
            else if (menu.ButtonData[i].Type == ButtonTypes.DoSpecialFunction)
            {
                SpecialFunction Data = menu.ButtonData[i].SPFunction;
                Button1.GetComponent<Button>().onClick.AddListener(() =>
                {
                    Source.PlayOneShot(ButtonClickSound);
                    DoSpecialFunction(Data);
                });
            }
            else if (menu.ButtonData[i].Type == ButtonTypes.StartTask)
            {
                Task Data = menu.ButtonData[i].TaskToStart.CloneViaFakeSerialization();
                Button1.GetComponent<Button>().onClick.AddListener(() =>
                {
                    Source.PlayOneShot(ButtonClickSound);
                    StartTask(Data);
                    ShowMenu(Menus[0]);
                });
            }
            CurrentMenuButtons.Add(Button1);
        }

        FadeIn(MainCanvas.GetComponent<CanvasGroup>());
    }

    public enum SpecialFunction
    {
        PassTime,
        SaveEnergy,
        SlowOil,
        StopSlowOil
    }
    public void DoSpecialFunction(string name)
    {
        if (name == "PassTime")
        {
            PassTimeApply.gameObject.SetActive(true);
            PassTimeCancel.gameObject.SetActive(true);
            PassTimeInput.gameObject.SetActive(true);

            StartCoroutine(ShowPassTime());
        }
        else if (name == "SaveEnergy")
        {
            AddLogEntry("Saved Energy into Batterys; The public will enjoy this dedication.");
        }
        else if (name == "SlowOil")
        {
            OilSpeed = 0.5f;
            Task OilTask = new();
            OilTask.TaskName = "Slowing Oil";
            OilTask.TaskTime = 130f;
            OilTask.SpFunction = SpecialFunction.StopSlowOil;
            if (StartTask(OilTask))
                AddLogEntry("Slowing Oil, Oil is running at half speed.");
        }
        else if (name == "StopSlowOil")
        {
            AddLogEntry("Oil is running normally again.");
            OilSpeed = 1f;
        }
    }
    public void DoSpecialFunction(SpecialFunction Func)
    {
        DoSpecialFunction(Convert.ToString(Func));
    }

    public IEnumerator ShowPassTime()
    {
        MusicSource.gameObject.GetComponent<AudioLowPassFilter>().enabled = true;
        LeanTween.cancel(gameObject);
        LeanTween.value(gameObject, MusicSource.gameObject.GetComponent<AudioLowPassFilter>().cutoffFrequency, 600f, 2f).setOnUpdate((float val) =>
        {
            MusicSource.gameObject.GetComponent<AudioLowPassFilter>().cutoffFrequency = val;
        }).setEaseOutExpo();
        MainCanvas.GetComponent<CanvasGroup>().interactable = false;
        for (float alpha = 0f; alpha <= 1; alpha += 0.1f)
        {
            PassTimeParent.GetComponent<CanvasGroup>().alpha = alpha;
            yield return new WaitForSeconds(.1f);
        }
        PassTimeParent.GetComponent<CanvasGroup>().interactable = true;
        PassTimeParent.GetComponent<CanvasGroup>().blocksRaycasts = true;
    }

    public void CancelPassTime()
    {

        StopCoroutine(ShowPassTime());
        StartCoroutine(HidePassTime());
    }

    public void ApplyPassTime()
    {
        string TimeToPassString = PassTimeInput.text;
        if (TimeToPassString == null || TimeToPassString == "")
        {
            CancelPassTime();
            return;
        }
        else
        {
            bool tryparse = float.TryParse(TimeToPassString, out float UnSterilisedPass);
            if (!tryparse)
            {
                CancelPassTime();
                return;
            }
            int TimeToPass = Convert.ToInt32(Mathf.Clamp(UnSterilisedPass, 0, 3000));
            if (TimeToPass == 0)
            {
                CancelPassTime();
                return;
            }
            else
            {
                Paused = true;
                TimeToPass = Convert.ToInt32(Mathf.Clamp(TimeToPass, 0f, (InterTime - CrunchTimeMusicDeadline) - 5));
                StartCoroutine(PassTime(TimeToPass));
            }
        }
    }

    public IEnumerator PassTime(float ForHowLong)
    {
        PassTimeApply.gameObject.SetActive(false);
        PassTimeCancel.gameObject.SetActive(false);
        PassTimeInput.gameObject.SetActive(false);
        PassTimeParent.GetComponent<CanvasGroup>().interactable = false;
        Time.timeScale = Convert.ToInt32(ForHowLong / 15);
        float ToSkipTo = InterTime - ForHowLong;
        Debug.Log($"Passing time from {InterTime} to {ToSkipTo} at {Convert.ToInt32(Mathf.Clamp((InterTime - ForHowLong) / 15, 1, 100))} speed.");
        Paused = false;
        yield return new WaitUntil(() => InterTime <= ToSkipTo);
        Time.timeScale = 1;
        CancelPassTime();
        PassTimeApply.gameObject.SetActive(true);
        PassTimeCancel.gameObject.SetActive(true);
        PassTimeInput.gameObject.SetActive(true);
    }
    public IEnumerator HidePassTime()
    {
        LeanTween.cancel(gameObject);
        LeanTween.value(gameObject, MusicSource.gameObject.GetComponent<AudioLowPassFilter>().cutoffFrequency, 22000f, 2f).setOnUpdate((float val) =>
        {
            MusicSource.gameObject.GetComponent<AudioLowPassFilter>().cutoffFrequency = val;
            if (val >= 22000f)
            {
                MusicSource.gameObject.GetComponent<AudioLowPassFilter>().enabled = false;
            }
        });
        MainCanvas.GetComponent<CanvasGroup>().interactable = true;
        PassTimeParent.GetComponent<CanvasGroup>().interactable = false;
        PassTimeParent.GetComponent<CanvasGroup>().blocksRaycasts = false;

        for (float alpha = PassTimeParent.GetComponent<CanvasGroup>().alpha; alpha >= 0; alpha -= 0.1f)
        {
            PassTimeParent.GetComponent<CanvasGroup>().alpha = alpha;
            yield return new WaitForSeconds(.1f);
        }
    }

    public bool StartTask(Task ToStart)
    {
        if (RunningTasks.Count >= 4)
        {
            Source.PlayOneShot(TaskFailSound);
            AddLogEntry("You cannot start more than 4 tasks.");
            return false;
        }
        else
        {
            GetComponent<AudioSource>().PlayOneShot(TaskSound);
            RunningTasks.Add(ToStart);
            return true;
        }
    }
    private void StopGame()
    {
        Paused = true;
        Source.PlayOneShot(EndTime);
    }

    void Update()
    {
        if (Last != IntTime)
        {
            if (IntTime == 1 || IntTime == 2 || IntTime == 3)
            {
                Source.PlayOneShot(TimerTick);
                if (IntTime == 3)
                {
                    //RenderSettings.ambientSkyColor = ConvertedColour;
                    //RenderSettings.ambientIntensity = -0.4f;
                    LeanTween.value(MainCamera.gameObject, MainCamera.backgroundColor, Color.black, 2f).setOnUpdate((Color c) =>
                    {
                        MainCamera.backgroundColor = c;
                    });
                    LeanTween.value(gameObject, RenderSettings.ambientSkyColor, Color.black, 2f).setOnUpdate((Color c) =>
                    {
                        RenderSettings.ambientSkyColor = c;
                    });
                }
            }
            else if (IntTime == 0)
            {
                StopGame();
            }
        }
        Last = IntTime;
        if (LogEntries.Count > 0) LogText.text = LogEntries[CurrentLog];
        CurrentLogNumber.text = Convert.ToString(CurrentLog);
        if (TimeBeforeNextTick <= 0 && CountTicks)
        {
            CountTicks = false;
            StartCoroutine(PlayNewSong());
        }
        else if (CountTicks)
        {
            if (InterTime < CrunchTimeMusicDeadline)
            {
                CountTicks = false;

            }
            TimeBeforeNextTick -= Time.deltaTime * OilSpeed;
        }
        if (!Paused)
        {
            if (InterTime <= CrunchTimeMusicDeadline && MusicSource.isPlaying && !CrunchTimeMusicStopped)
            {
                CrunchTimeMusicStopped = true;
                LeanTween.value(gameObject, MusicSource.volume, 0f, 5f).setOnUpdate((float val) =>
                {
                    MusicSource.volume = val;
                }).setEaseOutExpo().setId(4, 4);
            }
            if (InterTime <= CrunchTimeStart && !CrunchTimeMusicStarted)
            {
                DontDestroyOnLoad(MusicSource.gameObject);
                LeanTween.cancel(gameObject, 4);
                CrunchTimeMusicStarted = true;
                MusicSource.Stop();
                MusicSource.volume = 1;
                MusicSource.PlayOneShot(CrunchTimeMusic);
                AddLogEntry("Oil is almost out; be on the watch. Robberies will happen a lot more.");
            }

            InterTime -= Time.deltaTime;
            IntTime = Mathf.CeilToInt(InterTime);

            Timer.text = TimeSpan.FromSeconds(IntTime).ToString("mm':'ss");

            for (int i = 0; i < RunningTasks.Count; i++)
            {
                if (i < RunningTasks.Count)
                {
                    Task item = RunningTasks[i];
                    item.ReduceTaskTimeBy(Time.deltaTime);

                    if (item.TaskTime <= 0)
                    {
                        DoSpecialFunction(item.SpFunction);

                        RunningTasks.Remove(item);
                        GetComponent<AudioSource>().PlayOneShot(TaskDoneSound);
                    }
                }
            }

        }

        foreach (var v in TaskObjects)
        {
            int i = Array.IndexOf(TaskObjects, v);
            if (i < 0 || i >= RunningTasks.Count || RunningTasks.Count == 0)
            {
                v.text = TaskEmptyStrings[i];
            }
            else
            {
                v.text = $"({TimeSpan.FromSeconds(RunningTasks[i].TaskTime).ToString("mm':'ss")}) {RunningTasks[i].TaskName}";
            }
        }
    }
}
