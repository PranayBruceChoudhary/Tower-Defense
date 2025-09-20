using System.Collections;
using UnityEngine;
using UnityEngine.UI;
public class WaveSpawner : MonoBehaviour
{
    public Transform enemyPrefab;
    public Transform TankPrefab;
    public Transform scoutPrefab;
    public Transform minibossPrefab;
    public Transform bossPrefab;
    public Transform spawnPoint;
    public float timeBetweenWaves = 20;
    private float countdown = 2f;
    public static int waveNumber = 0;
    public Text waveCountdownText;
    void Update()
    {
        if(countdown <= 0)
        {
            StartCoroutine(SpawnWave());
            countdown = timeBetweenWaves;
        }
        countdown -= Time.deltaTime;
        countdown = Mathf.Clamp(countdown, 0f, Mathf.Infinity);
        waveCountdownText.text = string.Format("{0:00.00}", countdown);
    }
    IEnumerator SpawnWave()
    {
        for(int i = 0; i < (waveNumber * 2) - 3; i++)
        {
            SpawnEnemy();
            yield return new WaitForSeconds(0.5f);
            
        }

        if (waveNumber % 2 == 0)
        {
            for (int i = 0; i < waveNumber / 2; i++)
            {
                SpawnTank();
                yield return new WaitForSeconds(1f);
            }
        }
        if(waveNumber % 3 == 0)
        {
            for(int i = 0; i < waveNumber; i++)
            {
                SpawnScout();
                yield return new WaitForSeconds(0.5f);
            }
        }
        if(waveNumber % 10 == 0)
        {
            for (int i = 0; i < waveNumber / 5; i++)
            {
                SpawnMiniBoss();
                yield return new WaitForSeconds(1.5f);
            }
        }
        if(waveNumber % 20 == 0)
        {
            for (int i = 0; i < waveNumber / 10; i++)
            {
                SpawnBoss();
                yield return new WaitForSeconds(1.5f);
            }
        }
        
        if(waveNumber == 23)
        {
            for(int i = 0; i < waveNumber + 1; i++)
            {
                SpawnMiniBoss();
                yield return new WaitForSeconds(1.5f);
                SpawnScout();
                yield return new WaitForSeconds(1.5f);
                SpawnTank();
                yield return new WaitForSeconds(1.5f);
            }
        }
        if(waveNumber == 50)
        {
            for(int i = 0; i < waveNumber / 2; i++)
            {
                SpawnMiniBoss();
                yield return new WaitForSeconds(1.5f);
                SpawnBoss();
                yield return new WaitForSeconds(1.5f);
            }
        }
        waveNumber++;
        PlayerStats.rounds++;
        Debug.Log("Wave Number : " + waveNumber);
    }

    void SpawnEnemy()
    {
        Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);
    }

    void SpawnTank()
    {
       Instantiate(TankPrefab, spawnPoint.position, spawnPoint.rotation);
    }

    void SpawnScout()
    {
        Instantiate(scoutPrefab, spawnPoint.position, spawnPoint.rotation);
    }
    void SpawnMiniBoss()
    {
        Instantiate(minibossPrefab, spawnPoint.position, spawnPoint.rotation);
    }
    void SpawnBoss()
    {
        Instantiate(bossPrefab, spawnPoint.position, spawnPoint.rotation);
    }

}
