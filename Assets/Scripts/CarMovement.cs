using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CarMovement : MonoBehaviour
{
    public GameObject FinishPanel;
    bool gameOver = false;
    public int Score = 0;
    public float Speed = 15f;
    public float LateralSpeed = 10f;
    private Rigidbody rb;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        Score = 0;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (gameOver == false)
        {
            Vector3 ForwardMovement = -transform.forward * Speed;
            float LateralInput = 0f;
            if (Input.GetKey("d"))
            {
                LateralInput = -1f;
            }
            if (Input.GetKey("a"))
            {
                LateralInput = 1f;
            }
            Vector3 LateralMovement = transform.right * LateralSpeed * LateralInput;

            rb.velocity = ForwardMovement + LateralMovement;
        }
        else if (gameOver == true)
        {
           rb.velocity = Vector3.zero;
        }

    }

    private void OnCollisionEnter(Collision collision)
    {

        if (collision.collider.tag == "Obstacle")
        {
            gameOver = true;
           
            FindObjectOfType<GameManager>().GameOver();
        }
        if (collision.collider.tag == "Coin")
        {
            Score++;
            Destroy(collision.gameObject);
        }

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Finish"))
        {
            gameOver = true;
            FindObjectOfType<GameManager>().Finish();
        }
    }
    private void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        gameOver = false;
    }
}

