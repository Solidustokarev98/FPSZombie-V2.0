using UnityEngine;

[AddComponentMenu("My components/Level ammo/Ammo")]
public class Ammo : MonoBehaviour
{
    public GunScript myPlayer;
    public float addAmmo = 40f;
    private float maxAmmo=150f;
    private void OnTriggerEnter(Collider myCollider)
    {
        if (myCollider.CompareTag("Weapon"))
        {
            //GunScript myPlayer = myCollider.GetComponent<GunScript>();
            if (myPlayer != null) // Проверяем, что myPlayer не равен null
            {
                if(myPlayer.bulletsIHave< maxAmmo)
                {
                    myPlayer.bulletsIHave += addAmmo;
                    myPlayer.bulletsIHave = Mathf.Clamp(myPlayer.bulletsIHave, 0.0f, maxAmmo);
                    Destroy(gameObject);
                }
                else
                {
                    Debug.Log("Максимальное количество патронов, аммуниция остаётся в игре.");
                }
                
            }
            else
            {
                Debug.LogWarning("myPlayer не установлен! Проверьте инспектор.");
            }
        }
    }
}
