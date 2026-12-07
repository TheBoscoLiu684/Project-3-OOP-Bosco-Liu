using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TMPro;

public class WaveManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [System.Serializable]
    public class Wave
    {
        public List<GameObject> wave;//allows being to create a list in a list. Stores the different waves 1-5.
    }

    public List<Wave> waves;//inside the wave list. stores the contents of each wave
    public List<GameObject> activeEnemies;//list of active enemies in the scene aka not dead
    public Transform spawnPoint;
    public TextMeshProUGUI waveUI;
    public int currentWave;
    public bool isSpawning;
    public bool isCounting;
    void Start()
    {
        currentWave = 0;
        StartCoroutine(SpawnNextWave());

    }

    void Update()
    {
        if(!isCounting)//if the timer for the spawning the next wave is not currently counting down. Update the UI
        {
            UpdateWaveUI();
        }
        if(activeEnemies.Count == 0 && !isSpawning && currentWave < waves.Count)
        {
            StartCoroutine(SpawnNextWave());
        }
    }

    IEnumerator SpawnWave()
    {
        isSpawning = true;
        foreach (GameObject enemy in waves[currentWave].wave)//spawns the contents of the "waves" list
        {
            //int randomSpawn = Random.Range(0, spawnPoints.Count);
            GameObject spawn = Instantiate(enemy, spawnPoint.position, Quaternion.identity);
            spawn.GetComponent<EnemyScript>().waveManager = this;//ensures that enemies track onto the player when Instantiated
            activeEnemies.Add(spawn);//adds the enemy to the active enemy list
            yield return new WaitForSeconds(1f);
        }
        isSpawning = false;
    }

    IEnumerator SpawnNextWave()
    {
        isSpawning = true;
        isCounting = true;
        for (int i = 5; i > 0; i--)
        {
            waveUI.text = "Next Wave In: " + i;
            yield return new WaitForSeconds(1f);
        }
        isCounting = false;
        isSpawning = false;
        currentWave++;
        StartCoroutine(SpawnWave());
    }
    public void RemoveEnemy(GameObject enemy)
    {
        //Debug.Log("enemy removed, enemies remaining: " + activeEnemies.Count);
        activeEnemies.Remove(enemy);//removes the enemy from the active enemy list when they die
    }

    void UpdateWaveUI()
    {
        waveUI.text = "Wave: " + (currentWave + 1) + "\nEnemies Left: " + activeEnemies.Count;
    }
}
