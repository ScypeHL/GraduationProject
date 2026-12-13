using System;
using UnityEngine;
using UnityEngine.AI;

public class BossBehaviour : MonoBehaviour
{
    AttackHandler attackHandler;
    Character target;
    Character self;
    float timer;
    float interval = 4f;
    int dice;

    int aggresiveLevel;
    int defensiveLevel;

    System.Random rng = new System.Random();

    private void Awake()
    {
        attackHandler = GetComponent<AttackHandler>();
        self = GetComponent<Character>();
    }

    private void Start()
    {
        target = GameManager.instance.player.GetComponent<Character>();
    }

    private void Update()
    {
        float distance = Vector3.Distance(GameManager.instance.player.transform.position, transform.position);

        if (self.isDead == false)
        {
            timer -= Time.deltaTime;
            if (timer < 0) 
            {
                timer = interval;

                dice = rng.Next(0, 21);
                aggresiveLevel = (int)distance / 2;
                if (distance < 20) make_move();
            }
        }
    }

    private void make_move() 
    {
        Vector3 diff = MouseInput.instance.mouseInputPos - transform.position;
        float rot = Mathf.Atan2(diff.z, diff.x);

        dice = dice - defensiveLevel + aggresiveLevel;
        dice = Math.Clamp(dice, 0, 20);
        print(dice);

        if (dice < 11)
        {
            gameObject.GetComponent<NavMeshAgent>().SetDestination(transform.position - diff);
        }
        else 
        {
            attackHandler.Attack(target);
        }
    }
}