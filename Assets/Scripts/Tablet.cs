using UnityEngine;

[AddComponentMenu("My components/Level health/Tablet")]
public class Tablet : MonoBehaviour
{
    public PlayerMovementScript myPlayer;
    public float addHealtgh = 40f;
    private void OnTriggerEnter(Collider myCollider)
    {
        if (myCollider.CompareTag("Player"))
        {
            if (myPlayer != null) // Проверяем, что myPlayer не равен null
            {
                if (myPlayer.health < myPlayer.maxHealth)
                {
                    myPlayer.health += addHealtgh;
                    myPlayer.health = Mathf.Clamp(myPlayer.health, 0, myPlayer.maxHealth);
                    Destroy(gameObject);
                }
                else
                {
                    Debug.Log("Здоровье игрока уже максимальное, аптечка остаётся в игре.");
                }

            }
            else
            {
                Debug.LogWarning("myPlayer не установлен! Проверьте инспектор.");
            }
        }
    }
}
