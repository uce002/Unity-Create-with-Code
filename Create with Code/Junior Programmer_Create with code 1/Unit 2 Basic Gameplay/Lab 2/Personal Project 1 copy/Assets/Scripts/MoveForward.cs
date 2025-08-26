using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveForward : MonoBehaviour
{
    public float speed = 5.0f;
    public float lowerBound = -20;

    //calling the player controller class and calling it playercontroller script
    private GameManager gameManager;

    void Start()
    {
        //Find gameobject player in scene and get its component i.e. its script
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
    }

    void Update()
    {
        if (gameManager.isGameActive)
        {
            transform.Translate(Vector3.back * Time.deltaTime * speed, Space.World);

            if (transform.position.z < lowerBound)
            {
                Destroy(gameObject);
            }
        }
    }
}
