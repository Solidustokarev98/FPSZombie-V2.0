using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public Text messageText;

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

    public void ShowMessage(string message)
    {
        messageText.text = message;
        Invoke("ClearMessage", 2f); // очищаем сообщение через 2 секунды
    }

    private void ClearMessage()
    {
        messageText.text = "";
    }
}