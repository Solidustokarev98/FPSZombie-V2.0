using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public GameObject inventoryPanel; // Ссылка на панель инвентаря
    public GameObject itemSlotPrefab; // Префаб элемента инвентаря
    public Transform itemsParent; // Туда будем добавлять элементы инвентаря

    private void Start()
    {
        inventoryPanel.SetActive(false); // Начнем с того, что инвентарь скрыт
    }

    public void ToggleInventory()
    {
        inventoryPanel.SetActive(!inventoryPanel.activeSelf);
        UpdateInventoryUI();
    }

    public void UpdateInventoryUI()
    {
        // Удалите старые элементы
        foreach (Transform child in itemsParent)
        {
            Destroy(child.gameObject);
        }

        // Добавьте новые элементы
        foreach (var item in Inventory.Instance.items)
        {
            GameObject slot = Instantiate(itemSlotPrefab, itemsParent);
            slot.GetComponentInChildren<Text>().text = $"{item.itemName} x {item.quantity}"; // Обновляем текст
            slot.GetComponentInChildren<Image>().sprite = item.icon; // Обновляем иконку, если есть
        }
    }
}