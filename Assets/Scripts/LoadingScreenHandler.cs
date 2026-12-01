using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScreenHandler : MonoBehaviour
{

    public int ToLoad;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SceneManager.LoadSceneAsync(ToLoad);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
