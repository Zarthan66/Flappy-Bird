using UnityEngine;

public class ScoreArea : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player entered score area [" + GameManager.Instance.Score + "]");
            GameManager.Instance.AddScore();
        }
    }
}
