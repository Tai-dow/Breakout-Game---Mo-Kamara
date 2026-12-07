using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class BatBehaviour : MonoBehaviour
{

    float speed = 5f;
    int score = 0;

    public int GetScore()
    {
        return score;
    }

    public TextMeshProUGUI scoreText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if ((Input.GetKey(KeyCode.A) && gameObject.name == "Trampoline_Bat") || (Input.GetKey(KeyCode.LeftArrow) && gameObject.name == "Trampoline_Bat"))
        {
            transform.localPosition += Vector3.left * speed * Time.deltaTime;
        }
        else if ((Input.GetKey(KeyCode.D) && gameObject.name == "Trampoline_Bat") || (Input.GetKey(KeyCode.RightArrow) && gameObject.name == "Trampoline_Bat"))
        {
            transform.localPosition += Vector3.right * speed * Time.deltaTime;
        }

        
    }

    public void IncreaseScore()
    {
        score++;
        scoreText.text = "Score: " + score;

    }
}
