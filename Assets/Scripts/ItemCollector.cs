using UnityEngine;

public class ItemCollector : MonoBehaviour
{
    public string itemName; // Название предмета. Убедитесь, что это соответствует вашему объекту.

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // Предполагаем, что у игрока есть тег "Player"
        {
            CollectItem();
        }
    }

    void CollectItem()
    {
        // Можно добавить логику для инвентаря здесь
        Debug.Log("Предмет " + itemName + " подобран!");

        // Сохраняем состояние, что предмет был собран
        PlayerPrefs.SetInt(itemName, 1);
        PlayerPrefs.Save();

        //Destroy(gameObject); // Удаляем предмет после сбора
    }
}