using UnityEngine;

public class MuseumRobotAI : MonoBehaviour
{
    public float walkSpeed = 1.2f;
    public float patrolDistance = 2f;
    public float greetingDistance = 2.5f;

    public Transform player;

    private Animator animator;
    private Vector3 startPoint;
    private Vector3 endPoint;
    private Vector3 targetPoint;
    private bool greeted;

    void Start()
    {
        animator = GetComponent<Animator>();

        startPoint = transform.position;
        endPoint = startPoint + transform.forward * patrolDistance;
        targetPoint = endPoint;

        if (player == null && Camera.main != null)
            player = Camera.main.transform;
    }

    void Update()
    {
        if (player != null &&
            Vector3.Distance(transform.position, player.position)
            < greetingDistance)
        {
            animator.SetFloat("Blend", 0f);

            FaceTarget(player.position);

            if (!greeted)
            {
                animator.SetTrigger("Wave");
                greeted = true;
            }

            return;
        }

        greeted = false;

        animator.SetFloat("Blend", 0.5f);

        FaceTarget(targetPoint);

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPoint,
            walkSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, targetPoint) < 0.05f)
        {
            targetPoint = targetPoint == endPoint
                ? startPoint : endPoint;
        }
    }

    void FaceTarget(Vector3 target)
    {
        Vector3 direction = target - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(direction),
                Time.deltaTime * 5f
            );
        }
    }
}