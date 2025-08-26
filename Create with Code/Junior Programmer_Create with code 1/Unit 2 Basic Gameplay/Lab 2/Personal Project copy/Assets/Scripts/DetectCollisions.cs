using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetectCollisions : MonoBehaviour
{
    private PlayerController playerControllerScript;

    // Start is called before the first frame update
    void Start()
    {
        //playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        //when player colldes with obstacle (trigger is on) destroy player and endgame
        //PUT LIVES IN EVENTUALLY
        if (other.CompareTag("Obstacle") || other.CompareTag("Wall"))
        {
            //playerControllerScript.gameOver = true;
            Debug.Log("Game Over");
            Destroy(gameObject);
            //Application.Quit();
        }
        //PUT EFFECTS IN THIS ONE
        if (other.CompareTag("Coin"))
        {
            Destroy(other.gameObject);
            Debug.Log("Score +1");
        }
    }

}
