using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static bool gameEnded = false;

    public GameObject gameoverUI;
    public GameObject tipsAndfactsUI;
    // Update is called once per frame
    void Start()
    {
        gameEnded = false;
    }

    void Update()
    {
     if(gameEnded)
     {
        return;
     }
     if(PlayerStats.Lives <= 0 || WaveSpawner.waveNumber == 100)
     {
        EndGame();
     }  
    }

    void EndGame()
    {
        /*
        xforeach(Sound s in audioManager.sounds)
        {
            if(s.name != "Defeat")
            {
                s.disable = true;
            }
        }
        */
        FindObjectOfType<audioManager>().Play("Defeat");
        gameEnded = true;
        gameoverUI.SetActive(true);
        tipsAndfactsUI.SetActive(true);

    }
}
