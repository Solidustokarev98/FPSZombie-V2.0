using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public class DamageRedEffectHDRP : MonoBehaviour
{
    public Volume volume;              // Ссылка на Global Volume с Color Adjustments
    public float maxHealth = 100f;     // Максимальное здоровье игрока
    private float currentHealth;        // Текущее здоровье игрока

    private Vignette vignette;
    private PlayerMovementScript playerMovement;

    void Start()
    {
        currentHealth = maxHealth;

        if (volume.profile.TryGet<Vignette>(out var ca))
        {
            vignette = ca;
        }
        playerMovement = GetComponent<PlayerMovementScript>();
    }

    void Update()
    {
        if (vignette != null && playerMovement != null)
        {
            // Вычисляем интенсивность эффекта: чем меньше здоровье - тем сильнее красный фильтр
            float healthRatio = Mathf.Clamp01(playerMovement.health / maxHealth);
            float intensity = 1f - healthRatio; // 0 при full HP, 1 при 0 HP

            // Плавно меняем цвет фильтра от белого к красному
            vignette.color.value = Color.Lerp(Color.white, Color.red, intensity);
        }
    }

    // Метод для уменьшения здоровья и обновления эффекта
    public void TakeDamage(float damageAmount)
    {
        currentHealth = Mathf.Max(currentHealth - damageAmount, 0);
    }

    // Метод восстановления здоровья (при необходимости)
    public void Heal(float healAmount)
    {
        currentHealth = Mathf.Min(currentHealth + healAmount, maxHealth);
    }
}
