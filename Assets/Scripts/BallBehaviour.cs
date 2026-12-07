using System.Collections;
using System.ComponentModel.Design.Serialization;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using static UnityEditor.Experimental.GraphView.GraphView;

public class BallBehaviour : MonoBehaviour
{
    bool isPlaying = true;
    public float size = 1.0f;
    float speed = 5f;
    int score = 0;

    Vector2 forwardDirection;

    //public ParticleSystem hitParticles;

    public BatBehaviour player;

    private Rigidbody2D rb;

    public FlashUI flashUI;

    //This was added in an attempt to make the screen flash red when the ball hits the "danger zone" aka the red line.

    private void StopBall()
    {
        isPlaying = false;
        rb.linearVelocity = Vector3.zero;
        Destroy(gameObject);
    }

    //I think this causes the ball to despawn when it hits the "danger zone".

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Start()
    {
        float launchAngle = UnityEngine.Random.Range(-20f, 20f); // degrees
        Vector3 initialDirection = Quaternion.Euler(0f, 0f, launchAngle) * Vector3.up;
        rb.AddForce(initialDirection.normalized * speed, ForceMode2D.Impulse);
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            SceneManager.LoadScene("Game Scene");
        }
    }

    // Causes the game to fully restart when the space bar is pressed.
    private void FixedUpdate()
    {
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isPlaying)
        {
            switch (collision.gameObject.name)
            {

            case "Trampoline_Bat":
                break;

            case "Bone_(Brick)(Clone)":
                    player.IncreaseScore();
                    Destroy(collision.gameObject);
               break;

            case "Danger_Zone":
                Debug.Log("You Lose!");
                    StopBall();
                break;

            default:
                Debug.Log("Coliided with unknown object: " + collision);
                break;
            }

        }
    }


}
        

