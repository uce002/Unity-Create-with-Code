using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed;
    public float jumpForce = 7;
    public bool gameOver = false;
    private bool onGround = true;
    public int pointValue;

    private Vector3 moveDist = new Vector3(1.75f, 0, 0);
    private Rigidbody playerRb;
    private GameManager gameManager;

    // Start is called before the first frame update
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!gameOver)
        {
            movePlayer();
        }
    }

    //moves player based on WASD input
    void movePlayer()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            transform.position -= moveDist;
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            transform.position += moveDist;
        }
        if (Input.GetKeyDown(KeyCode.W) && onGround)
        {
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            onGround = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            onGround = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        //when player colldes with obstacle (trigger is on) destroy player and endgame
        //PUT LIVES IN EVENTUALLY
        if (other.CompareTag("Obstacle") || other.CompareTag("Wall"))
        {
            //playerControllerScript.gameOver = true;
            gameManager.GameOver();
            gameManager.isGameActive = false;
            Destroy(gameObject);
            //Application.Quit();
        }
        //PUT EFFECTS IN THIS ONE
        if (other.CompareTag("Coin"))
        {
            Destroy(other.gameObject);
            gameManager.UpdateScore(pointValue);
        }
    }

}
