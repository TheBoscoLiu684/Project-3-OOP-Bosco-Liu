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
        public List<GameObject> wave;
    }

    public List<Wave> waves;
    public List<GameObject> activeEnemies;
    public Transform spawnPoint;
    public TextMeshProUGUI waveUI;
    public int currentWave;
    public bool isSpawning;
    public bool isCounting;
    void Start()
    {
        currentWave = 0;
        StartCoroutine(SpawnWave());

    }

    void Update()
    {
        if(!isCounting)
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
        foreach (GameObject enemy in waves[currentWave].wave)
        {
            GameObject spawn = Instantiate(enemy, spawnPoint.position, Quaternion.identity);
            spawn.GetComponent<EnemyScript>().waveManager = this;
            activeEnemies.Add(spawn);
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
        activeEnemies.Remove(enemy);
    }

    void UpdateWaveUI()
    {
        waveUI.text = "Wave: " + (currentWave + 1) + "\nEnemies Left: " + activeEnemies.Count;
    }
}
