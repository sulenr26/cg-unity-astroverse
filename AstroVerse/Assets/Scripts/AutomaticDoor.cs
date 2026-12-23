using UnityEngine;

[RequireComponent(typeof(Animator))]
public class AutomaticDoor : MonoBehaviour
{
    public Transform player;
    public float openDistance = 4f;
    public float closeDistance = 5f;

    private Animator animator;
    private bool isOpen = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        animator.SetBool("IsOpen", false);
    }

    void Update()
    {
        if (player == null)
            return;

        float distance = Vector3.Distance(
            player.position,
            transform.position
        );

        if (!isOpen && distance <= openDistance)
        {
            isOpen = true;
            animator.SetBool("IsOpen", true);
        }
        else if (isOpen && distance >= closeDistance)
        {
            isOpen = false;
            animator.SetBool("IsOpen", false);
        }
    }
}