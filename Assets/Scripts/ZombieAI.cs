using System.Collections;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class ZombieAI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Transform target;
    [SerializeField] Transform attackPoint;
    [SerializeField] LayerMask targetLayer;
    [SerializeField] Transform SpawnPoint;
    [SerializeField] Transform LocalTargetPoint;
    public GameObject LarmPalm;
    public GameObject LForearm;
    public GameObject LUpperarm;
    public GameObject RarmPalm;
    public GameObject RForearm;
    public GameObject RUpperarm;
    public GameObject LlegCalf;
    public GameObject LlegThigh;
    public GameObject RlegCalf;
    public GameObject RlegThigh;
    public GameObject headPrefab;
    public GameObject bloodEffectPrefab;
    public GameObject headExplosionEffectPrefab;

    [Header("Movement")]
    [SerializeField] float chaseDistance = 10f;
    [SerializeField] float attackDistance = 3.5f;
    [SerializeField] float speedWalk = 0.5f;
    [SerializeField] float speedRun = 5f;

    [Header("Attack")]
    [SerializeField] int attackDamage = 10;
    [SerializeField] float attackRate = 1.0f;
    [SerializeField] float attackRadius = 0.6f;
    [SerializeField] float attackDelay = 0.2f;

    [Header("Health")]
    [SerializeField] int maxHealth = 50;
    [SerializeField] float deathDisableTime = 25f;

    [Header("Sound")]
    [SerializeField] AudioSource walkSound;
    [SerializeField] AudioSource runSound;

    private NavMeshAgent myAgent;
    private Animator myAnim;
    private int currentHealth;
    private bool isDead = false;
    private float lastAttackTime = -999f;

    void Start()
    {
        myAgent = GetComponent<NavMeshAgent>();
        myAnim = GetComponent<Animator>();
        currentHealth = maxHealth;
        SetLocalTargetPoint();
        myAgent.speed = speedWalk;

        if (target == null)
            Debug.LogWarning("ZombieAI: target не назначен в инспекторе.");
    }

    public void SetLocalTargetPoint()
    {
        LocalTargetPoint.position = SpawnPoint.position + new Vector3(Random.Range(-6, 6), 0, Random.Range(-6, 6));
    }

    public void NewPoint()
    {
        if ((transform.position - LocalTargetPoint.position).magnitude < 1)
        {
            LocalTargetPoint.position = SpawnPoint.position + new Vector3(Random.Range(-20, 20), 0, Random.Range(-20, 20));
        }
    }

    void Update()
    {
        if (isDead || target == null) return;

        float distance = Vector3.Distance(transform.position, target.position);
        if (distance > chaseDistance)
        {
            SetAnim(idle: true, run: false, attack: false, false);
            NewPoint();
            myAgent.SetDestination(LocalTargetPoint.position);
        }
        else if (distance <= chaseDistance && distance > attackDistance)
        {
            if (!myAgent.enabled)
            {
                myAgent.enabled = true;
            }
            myAgent.speed = speedRun;
            myAgent.SetDestination(target.position);
            SetAnim(idle: false, run: true, attack: false, false);
        }
        else
        {
            if (myAgent.enabled) myAgent.enabled = false;
            SetAnim(idle: false, run: false, attack: true, false);
            attackRate -= Time.deltaTime;
            if (attackRate <= 0)
            {
                AttackMan(target.gameObject, attackDamage);
                attackRate = 1;
            }
        }
    }

    void SetAnim(bool idle, bool run, bool attack, bool death)
    {
        if (idle)
        {
            runSound.Play();
            myAnim.Play("Z_Walk_InPlace");
        }
        else if (run)
        {
            walkSound.Play();
            myAnim.Play("Z_Run_InPlace");
        }
        else if (attack)
        {
            myAnim.Play("Z_Attack");
        }
        else if (death)
        {
            myAnim.Play("Z_FallingForward");
        }
    }

    public void AttackMan(GameObject man, float damage)
    {
        man.GetComponent<PlayerMovementScript>().TakeDamage(damage);
    }

    public void TakeDamage(int dmg, BodyPart part)
    {
        if (isDead) return; // Проверка на смерть, чтобы не выполнять логику повторно
        currentHealth -= dmg;
        if (myAnim != null) myAnim.SetTrigger("Hurt");

        if (currentHealth <= 0)
        {
            Die();
        }

        switch (part)
        {
            case BodyPart.Head:
                HandleHeadShot(); // Обработка попадания в голову
                break;

            case BodyPart.LeftArm:
                HandleLeftArmShot(); // Обработка попадания в левую руку
                break;

            case BodyPart.RightArm:
                HandleRightArmShot(); // Обработка попадания в правую руку
                break;

            case BodyPart.LeftLeg:
                HandleLeftLegShot(); // Обработка попадания в левую ногу
                break;

            case BodyPart.RightLeg:
                HandleRightLegShot(); // Обработка попадания в правую ногу
                break;

            case BodyPart.Body:
                // Обработка попадания в тело, если необходимо
                break;
        }
    }

    private void HandleHeadShot()
    {
        Instantiate(headExplosionEffectPrefab, transform.position, Quaternion.identity);
        Die(); // Убить зомби мгновенно
    }

    private void HandleLeftArmShot()
    {
        // Здесь мы должны удалить соответствующую конечность
        Destroy(LeftArmPart()); // Уничтожает одну из частей левой руки
        Instantiate(bloodEffectPrefab, transform.position, Quaternion.identity);
    }

    private void HandleRightArmShot()
    {
        Destroy(RightArmPart()); // Уничтожает одну из частей правой руки
        Instantiate(bloodEffectPrefab, transform.position, Quaternion.identity);
    }

    private void HandleLeftLegShot()
    {
        Destroy(LeftLegPart()); // Уничтожает одну из частей левой ноги
        Instantiate(bloodEffectPrefab, transform.position, Quaternion.identity);
    }

    private void HandleRightLegShot()
    {
        Destroy(RightLegPart()); // Уничтожает одну из частей правой ноги
        Instantiate(bloodEffectPrefab, transform.position, Quaternion.identity);
    }

    private GameObject LeftArmPart()
    {
        // Показываем какую именно часть оторвать, здесь можете настроить
        // Например, как мы их отрываем: оторваем обычно от самой "конечной" части
        // Это может быть произведено на основе логики вашего персонажа
        if (LarmPalm.activeSelf) return LarmPalm;
        if (LForearm.activeSelf) return LForearm;
        if (LUpperarm.activeSelf) return LUpperarm;

        return null;
    }

    private GameObject RightArmPart()
    {
        if (RarmPalm.activeSelf) return RarmPalm;
        if (RForearm.activeSelf) return RForearm;
        if (RUpperarm.activeSelf) return RUpperarm;

        return null;
    }

    private GameObject LeftLegPart()
    {
        if (LlegCalf.activeSelf) return LlegCalf;
        if (LlegThigh.activeSelf) return LlegThigh;

        return null;
    }

    private GameObject RightLegPart()
    {
        if (RlegCalf.activeSelf) return RlegCalf;
        if (RlegThigh.activeSelf) return RlegThigh;

        return null;
    }



    void Die()
    {
        if (isDead) return;

        isDead = true;
        SetAnim(idle: false, run: false, attack: false, true);
        if (myAgent != null) myAgent.enabled = false;

        Collider[] cols = GetComponentsInChildren<Collider>();
        foreach (var c in cols) c.enabled = false;

        enabled = false;
            Destroy(gameObject, deathDisableTime);
    }

    BodyPart DetermineBodyPart()
    {
        // Здесь вы должны реализовать логику определения, какая часть тела была атакована (например, с помощью Raycast или Collider)
        return (BodyPart)Random.Range(0, 4); // Пример: случайно выбираем часть тела из всех доступных
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 center = (attackPoint != null) ? attackPoint.position : transform.position + transform.forward * 0.5f;
        Gizmos.DrawWireSphere(center, attackRadius);
    }
}

    // Перечисление для частей тела
public enum BodyPart
{
    Head,
    LeftArm,
    RightArm,
    LeftLeg,
    RightLeg,
    Body
}
