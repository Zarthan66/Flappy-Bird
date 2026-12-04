using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePrefab;
    public float spawnInterval = 2f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating(nameof(SpawnPipe), 0f, spawnInterval);

    }

    void SpawnPipe()
    {
        Instantiate(pipePrefab, transform.position, transform.rotation);        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
