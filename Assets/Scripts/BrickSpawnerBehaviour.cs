using UnityEngine;
public class BrickSpawnerBehaviour : MonoBehaviour
{

    int width = 8;
    int height = 4;
    public GameObject brickPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CreateBricks();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void CreateBricks()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0;y < height; y++)
            {
                Vector3 position = new
                Vector3(transform.position.x + x *2f, transform.position.y + y * 1.2f, 0);

                GameObject g0 = Instantiate(brickPrefab, position, Quaternion.identity);
                g0.SetActive(true);
            }
        }
    }
}
