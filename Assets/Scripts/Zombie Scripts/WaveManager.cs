using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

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
    public List<Transform> spawnPoints;
    public List<Transform> ammoSpawns;
    public AudioSource zombieNoise;
    public AudioClip zombieGroan;
    public float groanInterval = 10f;
    public float groanTimer;
    public TextMeshProUGUI waveUI;
    public GameObject ammo;
    public int currentWave;
    public bool isSpawning;
    public bool isCounting;
    public bool gameWin;
    void Start()
    {
        currentWave = 0;
        StartCoroutine(SpawnWave());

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

        if(activeEnemies.Count > 0)
        {
            groanTimer -= Time.deltaTime;
            if(groanTimer <= 0)
            {
                zombieNoise.PlayOneShot(zombieGroan);
                groanTimer = groanInterval;
            }
        }

        if(currentWave >= waves.Count)//win condition
        {
            SceneManager.LoadScene("GameOver");
        }
    }

    IEnumerator SpawnWave()
    {
        isSpawning = true;
        foreach (GameObject enemy in waves[currentWave].wave)//spawns the contents of the "waves" list
        {
            int randomSpawn = Random.Range(0, spawnPoints.Count);
            GameObject spawn = Instantiate(enemy, spawnPoints[randomSpawn].position, spawnPoints[randomSpawn].rotation);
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
        SpawnAmmo();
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

    void SpawnAmmo()
    {
        foreach(Transform points in ammoSpawns)
        {
            Instantiate(ammo, points.position, points.rotation);
        }
    }
}
