using UnityEngine;

public class GuardPatrol : MonoBehaviour
{
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float speed = 2f;

    private Transform currentTarget;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
        currentTarget = pointB;
    }

    void Update()
    {
        if (currentTarget == null) return;

        Vector3 direction = currentTarget.position - transform.position;
        Vector3 normalized = direction.normalized;

        // Move the guard
        transform.position = Vector3.MoveTowards(transform.position, currentTarget.position, speed * Time.deltaTime);

        // Update animator parameters
        animator.SetFloat("MoveX", normalized.x);
        animator.SetFloat("MoveY", normalized.y);
        animator.SetFloat("Speed", direction.magnitude);

        // Switch target when close
        if (direction.magnitude < 0.1f)
        {
            currentTarget = currentTarget == pointA ? pointB : pointA;
        }
    }
}
