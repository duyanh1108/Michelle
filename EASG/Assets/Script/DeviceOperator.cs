using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeviceOperator : MonoBehaviour
{
    public float radius = 1.5f;
    public GameObject interactionIndicator;

    private Collider2D currentTarget;

    void Update()
    {
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, radius);
        Collider2D newTarget = null;

        foreach (Collider2D hitCollider in hitColliders)
        {
            if (!hitCollider.CompareTag("Interactable")) continue; 

            Vector3 hitPosition = hitCollider.transform.position;
            hitPosition.z = transform.position.z;

            Vector3 direction = hitPosition - transform.position;
            float dot = Vector3.Dot(transform.right, direction.normalized);

            newTarget = hitCollider; 
            break; 
        }

        // Update popup visibility
        bool hasNewTarget = (newTarget != null);
        if (hasNewTarget != (currentTarget != null))
        {
            if (interactionIndicator != null)
                interactionIndicator.SetActive(hasNewTarget);
        }

        currentTarget = newTarget;

        // Interact if player presses C
        if (Input.GetKeyDown(KeyCode.C) && currentTarget != null)
        {
            currentTarget.SendMessage("Operate", SendMessageOptions.DontRequireReceiver);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
