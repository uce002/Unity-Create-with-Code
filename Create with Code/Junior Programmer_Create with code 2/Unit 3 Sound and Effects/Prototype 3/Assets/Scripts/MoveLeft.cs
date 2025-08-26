using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveLeft : MonoBehaviour
{

    private float speed = 30;
    //calling the player controller class and calling it playercontroller script
    private PlayerController playerControllerScript;
    private float leftBound = -6;

    // Start is called before the first frame update
    void Start()
    {
        //Find gameobject player in scene and get its component i.e. its script
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        //if game over is false, move obstacles and background left
        if (playerControllerScript.gameOver == false)
        {
            transform.Translate(Vector3.left * Time.deltaTime * speed);

            if(transform.position.x < leftBound && gameObject.CompareTag("Obstacle"))
            {
                Destroy(gameObject);
            }
        }
    }
}
