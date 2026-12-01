using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

[Serializable]
public class Leaderboard
{
    public List<string> scores = new List<string>();
    public List<string> usernames = new List<string>();
    public List<string> TMRusednames = new List<string>();
    public List<string> TMRscores = new List<string>();
    public List<string> TMRnames = new List<string>();
}
public class LeaderboardTest : MonoBehaviour
{
    public TMP_InputField URLBox;
    public TMP_InputField ColBox;
    public TMP_InputField DataBox;
    public TMP_InputField IDBox;

    public Leaderboard Preview;

    private string URL;
    private string GetURL;
    public void DoTheThing()
    {
        URL = $"{URLBox.text}&{ColBox.text}={DataBox.text}&cache={UnityEngine.Random.Range(0.0000000001f, 1f)}";
        print("the url is " + URL);
        StartCoroutine(GetRequest(URL));
    }

    public void DoTheOtherThing()
    {
        GetURL = $"https://docs.google.com/spreadsheets/d/{IDBox.text}/export?format=tsv&id={IDBox.text}&cache={UnityEngine.Random.Range(0.0000000001f, 1f)}";
        StartCoroutine(GetRequest(GetURL));
    }

    IEnumerator GetRequest(string url)
    {
        using UnityWebRequest www = UnityWebRequest.Get(url);
        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.Success)
        {
            Leaderboard thing = ConvertTSVToLeaderboard(www.downloadHandler.text);
            Preview = thing;
            Debug.Log("Received: " + www.downloadHandler.text);
        }
        else
        {
            Debug.Log("Error: " + www.error);
        }
    }

    Leaderboard ConvertTSVToLeaderboard(string tsvData)
    {
        if (string.IsNullOrWhiteSpace(tsvData))
        {
            Debug.LogError("TSV data is empty!");
            return null;
        }

        string[] lines = tsvData.Split('\n');
        Debug.Log($"TSV contains {lines.Length} lines.");

        if (lines.Length < 2)
        {
            Debug.LogError("TSV does not contain enough data rows.");
            return null;
        }

        Leaderboard leaderboard = new();

        foreach (var line in lines[1..]) // Skip header
        {
            string[] values = line.Trim().Split('\t');
            if (values.Length == 0 || string.IsNullOrWhiteSpace(values[0])) continue; // Skip empty lines

            if (values.Length > 0 && !string.IsNullOrWhiteSpace(values[0])) leaderboard.scores.Add(values[0]);
            if (values.Length > 1 && !string.IsNullOrWhiteSpace(values[1])) leaderboard.usernames.Add(values[1]);
            if (values.Length > 2 && !string.IsNullOrWhiteSpace(values[2])) leaderboard.TMRusednames.Add(values[2]);
            if (values.Length > 3 && !string.IsNullOrWhiteSpace(values[3])) leaderboard.TMRscores.Add(values[3]);
            if (values.Length > 4 && !string.IsNullOrWhiteSpace(values[4])) leaderboard.TMRnames.Add(values[4]);
        }

        Debug.Log("Leaderboard parsing complete.");
        return leaderboard;
    }
    public void SortCurrent()
    {
        SortBoard(Preview);
    }
    public void SortBoard(Leaderboard Borad)
    {
        if (Borad == null)
        {
            Debug.LogError("Leaderboard is null.");
            return;
        }
        int i = 0;
        int i2 = 0;
        for (int j = 0; j < Borad.TMRscores.Count - 1; j++)
        {
            i++;
            i2 = i - 1;
            while (Convert.ToInt32(Borad.TMRscores[i])! < Convert.ToInt32(Borad.TMRscores[i2]))
            {
                i2--;
                if (i2 == -1) break;
            }
            if (i != i2 + 1)
            {
                Borad.TMRscores.Insert(i2 + 1, Borad.TMRscores[i]);
                Borad.TMRscores.RemoveAt(i + 1);

                Borad.TMRnames.Insert(i2 + 1, Borad.TMRnames[i]);
                Borad.TMRnames.RemoveAt(i + 1);
            }
            //print("loop");
        }
        Borad.TMRnames.Reverse();
        Borad.TMRscores.Reverse();
    }
    // Update is called once per frame
    void Update()
    {

    }
}
