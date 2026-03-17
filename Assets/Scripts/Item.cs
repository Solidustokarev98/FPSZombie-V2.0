using UnityEngine;

[System.Serializable]
public class Item
{
    public string itemName; // Имя предмета
    public Sprite icon; // Иконка предмета (опционально)
    public int quantity; // Количество предметов (если применимо)

    public Item(string name, Sprite icon, int quantity = 1)
    {
        itemName = name;
        this.icon = icon;
        this.quantity = quantity;
    }
}