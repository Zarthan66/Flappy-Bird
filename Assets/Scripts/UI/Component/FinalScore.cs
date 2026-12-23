using TMPro;
using UnityEngine;

public class FinalScore : MonoBehaviour
{
    private void OnEnable()
    {
        GetComponent<TMP_Text>().text = $"Final Score: {GameManager.Instance.Score}";
    }
}
