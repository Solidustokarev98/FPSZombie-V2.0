using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance;
    public List<Item> items = new List<Item>(); // Список предметов в инвентаре
    public float totalFuel = 0f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddFuel(float amount)
    {
        totalFuel += amount;
    }
    public void AddItem(Item item)
    {
        // Проверяем, есть ли уже такой предмет в инвентаре
        foreach (var existingItem in items)
        {
            if (existingItem.itemName == item.itemName)
            {
                existingItem.quantity += item.quantity; // Увеличиваем количество
                return;
            }
        }

        // Если предмета нет, добавляем новый
        items.Add(item);
    }

    public void RemoveItem(Item item)
    {
        // Удаляем предмет из инвентаря
        items.Remove(item);
    }

    public void ShowInventory()
    {
        // Функция для вывода инвентаря (нужно будет добавить UI для отображения)
        foreach (var item in items)
        {
            Debug.Log($"{item.itemName}: {item.quantity}");
        }
    }
}
