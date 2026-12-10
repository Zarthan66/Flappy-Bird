using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePrefab;
    public GameObject finishPrefab;
    public float spawnInterval = 2f;
    public int totalPipesToSpawn = 10;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating(nameof(SpawnPipe), 0f, spawnInterval);
    }

    void SpawnPipe()
    {
        if(GameManager.Instance.CurrentState == GameState.Playing && totalPipesToSpawn > 0)
        {
            Instantiate(pipePrefab, transform.position, transform.rotation);
            totalPipesToSpawn--;

            if(totalPipesToSpawn == 0)
            {
                Instantiate(finishPrefab, transform.position, transform.rotation);
                CancelInvoke(nameof(SpawnPipe));
            }
        }
                   
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
