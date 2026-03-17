using UnityEngine;

public class CarDamage : MonoBehaviour
{
    [Header("Car Health")]
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("Damage Settings")]
    public float damageFromObjects = 20f;     // урон при столкновении с объектами (не зомби)
    public ParticleSystem bloodEffectPrefab;  // префаб эффекта крови (ParticleSystem)
    public GameObject explosionEffectPrefab;
    public ParticleSystem smokeEffectPrefab;
    private ParticleSystem smokeInstance;
    public float explosionRadius = 5f;
    public float explosionForce = 700f;

    public AudioSource bloodSound;
    public AudioSource damageSound;
    public AudioSource explodeSound;

    private bool isDestroyed = false;

    void Start()
    {
        currentHealth = maxHealth;
        if (smokeEffectPrefab != null)
        {
            smokeInstance = Instantiate(smokeEffectPrefab, transform); // Можно позиционировать на машине
            smokeInstance.Stop(); // Изначально эффект выключен
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isDestroyed) return;
        // Проверка тега столкнувшегося объекта
        if (collision.gameObject.CompareTag("Dummie"))
        {
            // Уничтожаем зомби с эффектом крови
            SpawnBloodEffect(collision.contacts[0].point);
            Destroy(collision.gameObject);
        }
        else if (collision.gameObject.CompareTag("LevelPart"))
        {
            if (collision.relativeVelocity.magnitude > 1f) // минимальная скорость для звука
            {
                TakeDamage(damageFromObjects);
                damageSound.Play();
            }
        }
    }

    private void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);
        
        Debug.Log($"Car Health: {currentHealth}/{maxHealth}");
        if (smokeInstance != null)
        {
            if (currentHealth <= 40 && currentHealth > 0)
            {
                if (!smokeInstance.isPlaying)
                {
                    smokeInstance.Play();
                }
            }
            else if (currentHealth <= 0)
            {
                if (smokeInstance.isPlaying)
                {
                    smokeInstance.Stop();
                }
            }
        }
        if (currentHealth <= 0)
        {
            isDestroyed = true;
            Explode();
        }
    }
    public TextMesh HUD_Health;
    //public MouseLookScript mls;
    void OnGUI()
    {
        if (!HUD_Health)
        {
            try
            {
                HUD_Health = GameObject.Find("HUD_Health").GetComponent<TextMesh>();
            }
            catch (System.Exception ex)
            {
                print("Couldnt find the HUD_Health ->" + ex.StackTrace.ToString());
            }
        }
        else
            HUD_Health.text = currentHealth.ToString();
    }
    private void SpawnBloodEffect(Vector3 position)
    {
        if (bloodEffectPrefab != null)
        {
            ParticleSystem blood = Instantiate(bloodEffectPrefab, position, Quaternion.identity);
            blood.Play();
            bloodSound.Play();
            Destroy(blood.gameObject, blood.main.duration + blood.main.startLifetime.constantMax);
        }
    }

    private void Explode()
    {
        Debug.Log("Машина взорвалась!");
        AudioSource.PlayClipAtPoint(explodeSound.clip, transform.position);
        // Создаём эффект взрыва
        if (explosionEffectPrefab != null)
        {
            Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
        }

        // Добавляем физический толчок объектам в радиусе взрыва
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);
        foreach (Collider nearbyObject in colliders)
        {
            Rigidbody rb = nearbyObject.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddExplosionForce(explosionForce, transform.position, explosionRadius);
            }
        }
        
        // Уничтожаем машину
        Destroy(gameObject);
        FindAnyObjectByType<GameManager>().GameOver();
    }
}