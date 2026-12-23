using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

public class CharacterMovement : MonoBehaviour
{
    NavMeshAgent agent;
    Character character;
    [SerializeField] MouseInput mouseInput;

    Animator animator;
    public float time;

    private void Awake() 
    {
        agent = GetComponent<NavMeshAgent>();
        character = GetComponent<Character>();
        animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        agent.speed = character.GetStats(StatsType.MoveSpeed).fvalue;
        agent.angularSpeed = 360f;
        agent.updateRotation = true;

        /*
        if (Input.GetMouseButtonDown(0))
        {
            SetDestination(mouseInput.mouseInputPos);
        }*/
    }

    public void SetDestination(Vector3 destinationPos) 
    {
        animator.speed = agent.speed / 5;
        agent.isStopped = false;
        agent.SetDestination(destinationPos);
    }

    public void Stop() 
    { 
        agent.isStopped = true;
    }
}
