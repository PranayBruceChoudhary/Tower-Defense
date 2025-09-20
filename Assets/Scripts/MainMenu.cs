using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string levelToLoad = "MainLevel";
    // Start is called before the first frame update
    public void Play()
    {
        SceneManager.LoadScene(levelToLoad);
        Debug.Log("Good Luck it's a challenging game");
    }

    // Update is called once per frame
    public void Quit()
    {

        Debug.Log("Enjoy the rest of the day");
        Application.Quit();
    }
}
