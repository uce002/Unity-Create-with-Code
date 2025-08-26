using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    //global variables can be used in any methods within this script (private) or in any other script in this project (public)
    //public array of animalPrefab gameobjects
    public GameObject[] obstaclePrefabs;
    public GameObject coin;

    private float spawnRangeX = 3;
    private float spawnPosZ = 8;
    private float spawnInterval = 1.5f;
    private float coinInterval = 2;

    private GameManager gameManager;

    //minus 0.2 seconds from spawnInterval after every 30 seconds using coroutine IEnumerator to make
    //obstacles move faster like subway surfers

    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();

        while (gameManager.isGameActive)
        {
            //Invoke repeating repeats code automatically
            InvokeRepeating("SpawnRandomBlock", 0, spawnInterval);
            InvokeRepeating("SpawnCoins", 0, coinInterval);
        }
    }

    // Update is called once per frame
    void Update()
    {
    }

    //void doesn't return anything, just does what's in the block of code like the Update function
    void SpawnRandomBlock()
    {
        //local variables, only able to be used within this method
        int obstacleIndex = Random.Range(0, obstaclePrefabs.Length);

        //spawn obstacle at random -3 to 3 on the x and -4 on the z
        //NEED TO CHANGE TO -3, 0, 3 INSTEAD OF RANDOM !!!!
        Vector3 spawnPos = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), 0.25f, spawnPosZ);

        //random index from animal prefab instntiated. at the above random x location at the normal rotation
        Instantiate(obstaclePrefabs[obstacleIndex], spawnPos, obstaclePrefabs[obstacleIndex].transform.rotation);
    }

    void SpawnCoins()
    {
        Vector3 spawnPosCoin = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), 0.75f, spawnPosZ);

        Instantiate(coin, spawnPosCoin, coin.transform.rotation);
    }
}
