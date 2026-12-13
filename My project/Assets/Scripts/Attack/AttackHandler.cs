using Mono.Cecil;
using UnityEngine;
using static Animate;

public class AttackHandler : MonoBehaviour
{
    [SerializeField] GameObject projectile;
    [SerializeField] float attackRange = 4f;
    [SerializeField] float attackTime = 2f;
    float attackTimer;

    Animate animate;
    CharacterMovement charMovenent;
    Character character;

    public Character target;

    private void Awake()
    {
        animate = GetComponentInChildren<Animate>();
        charMovenent = GetComponent<CharacterMovement>();
        character = GetComponent<Character>();
    }

    internal void Attack(Character targetObject)
    {
        target = targetObject;
        ProcessAttack();
    }

    private void Update()
    {
        if (target != null && target.isDead == false)
        {
        }
        AttackTimer();
        if (target != null && character.isDead == false)
        {
            ProcessAttack();
        }
    }

    private void AttackTimer() 
    {
        if (attackTimer > 0f) { attackTimer -= Time.deltaTime; }
    }

    private void ProcessAttack() 
    {
        float distance = Vector3.Distance(transform.position, target.transform.position);
        if (distance < attackRange)
        {
            float rangeDiff = attackRange / 3;
            attackRange += rangeDiff;
            if (attackTimer > 0f) { target = null; return; }

            Vector3 angleDiff = target.transform.position - transform.position;
            float angle = Mathf.Atan2(angleDiff.z, angleDiff.x);
            angle = angle / Mathf.PI * 180;
            angle = -angle + 90;
            gameObject.transform.rotation = Quaternion.Euler(0, angle, 0);

            attackTimer = attackTime / character.GetStats(StatsType.AttackSpeed).fvalue;

            charMovenent.Stop();

            animate.play_attack(AttackType.AUTO_ATTACK);
            if (projectile != null) { projectile.SetActive(false); projectile.SetActive(true); }
            else target.TakeDamage(character, 1);

            target = null;
            attackRange -= rangeDiff;
        }
        else
        {
            charMovenent.SetDestination(target.transform.position);
        }
    }
}
