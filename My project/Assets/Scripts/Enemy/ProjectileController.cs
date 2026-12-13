using System.Collections;
using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    bool isRotatable;
    int interval = 3;
    float timer;

    private void OnEnable()
    {
        timer = interval;
        gameObject.transform.localPosition = new Vector3(0 ,0 ,1);
    }

    private void OnDisable()
    {
        
    }

    private void FixedUpdate()
    {
        timer -= Time.deltaTime;
        gameObject.transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z + 0.1f);
        if (timer <= 0) 
        { 
            gameObject.SetActive(false);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        print(collision.gameObject.name);
        if (collision.gameObject.GetComponent<PlayerInputs>() != null) 
            collision.gameObject.GetComponent<Character>().TakeDamage(gameObject.GetComponentInParent<Character>(), 1f);
    }
}
