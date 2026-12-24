using UnityEngine;

public class AlienGreeting : MonoBehaviour
{
    public Transform player;
    public float greetingDistance = 4f;

    private Animator animator;
    private bool greeted;

    void Start()
    {
        animator = GetComponent<Animator>();
        animator.SetFloat("Blend", 0f);
    }

    void Update()
    {
        if (player == null)
            return;

        float distance = Vector3.Distance(
            transform.position, player.position);

        if (distance <= greetingDistance && !greeted)
        {
            animator.SetTrigger("Wave");
            greeted = true;
        }

        if (distance > greetingDistance + 1f)
        {
            greeted = false;
        }
    }
}