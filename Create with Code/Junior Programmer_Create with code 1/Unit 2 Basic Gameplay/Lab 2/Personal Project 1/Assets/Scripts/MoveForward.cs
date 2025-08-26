using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveForward : MonoBehaviour
{
    public float speed = 5.0f;
    public float lowerBound = -20;

    //calling the player controller class and calling it playercontroller script
    private PlayerController playerControllerScript;

    void Start()
    {
        //Find gameobject player in scene and get its component i.e. its script
        //playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    void Update()
    {
        transform.Translate(Vector3.back * Time.deltaTime * speed, Space.World);

        if (transform.position.z < lowerBound)
        {
            Destroy(gameObject);
        }
    }
}
