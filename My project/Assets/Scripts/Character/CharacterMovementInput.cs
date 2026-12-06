using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class CharacterMovementInput : MonoBehaviour
{
    [SerializeField] MouseInput mouseInput;
    CharacterMovement characterMovement;
    [SerializeField] float rotationSpeed;

    private void Awake()
    {
        characterMovement = GetComponent<CharacterMovement>();
    }

    private void Update() 
    {
    }

    public void MoveCharacter() 
    {
        characterMovement.SetDestination(mouseInput.mouseInputPos);
        /*
        Vector3 diff = mouseInput.mouseInputPos - gameObject.transform.position;
        float angle;
        angle = Mathf.Atan2(diff.z, diff.x);
        angle = angle / Mathf.PI * 180;
        angle = gameObject.transform.rotation.y - (-angle + 90) / 100 * rotationSpeed;
        gameObject.transform.rotation = Quaternion.Euler(0, angle, 0);
        */
    }
}
