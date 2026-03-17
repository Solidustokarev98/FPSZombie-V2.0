using UnityEngine;

public class EndSecondLevel : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Triggered with: {other.gameObject.name}");
        if (other.CompareTag("Player"))
        {
            Debug.Log("Уровень пройден");
            FindObjectOfType<GameManager>().EndLevel();
        }
    }
}
