using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    //global variables can be used in any methods within this script (private) or in any other script in this project (public)
    //public array of animalPrefab gameobjects
    public GameObject[] animalPrefabs;

    private float spawnRangeX = 20;
    private float spawnPosZ = 20;
    private float startDelay = 2;
    private float spawnInterval = 1.5f;

    // Start is called before the first frame update
    void Start()
    {
        //spawn animal at 2 seconds then every 1.5 seconds using the spawnrandomanimal function.
        //Invoke repeating repeats code automatically
        InvokeRepeating("SpawnRandomAnimal", startDelay, spawnInterval);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //void doesn't return anything, just does what's in the block of code like the Update function
    void SpawnRandomAnimal()
    {
        {
            //local variables, only able to be used within this method
            int animalIndex = Random.Range(0, animalPrefabs.Length);

            //spawn animal at random -20 to 20 x position and 20 z
            Vector3 spawnPos = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), 0, spawnPosZ);

            //random index from animal prefab instntiated. at the above random x location at the normal rotation
            Instantiate(animalPrefabs[animalIndex], spawnPos, animalPrefabs[animalIndex].transform.rotation);
        }

    }
}
