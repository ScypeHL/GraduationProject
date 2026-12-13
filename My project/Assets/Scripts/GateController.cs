using UnityEngine;

public class GateController : MonoBehaviour
{
    [SerializeField] GameObject requirement;

    private void FixedUpdate()
    {
        if (requirement.GetComponent<Character>().isDead) Destroy(gameObject);
    }
}
