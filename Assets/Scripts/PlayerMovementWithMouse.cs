using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class PlayerMovementWithMouse : MonoBehaviour
{
    [SerializeField] private float speed = 3f;

    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 input;
    public bool isMove = false;
    private Vector2 direction;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            input = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            isMove = true; 
        }
        direction = (input - rb.position).normalized;

        animator.SetFloat("Horizontal", direction.x);
        animator.SetFloat("Vertical", direction.y);
        animator.SetFloat("Speed", isMove? 1:0);

    }

    private void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        if (isMove)
        {
            rb.MovePosition(rb.position + direction * speed * Time.fixedDeltaTime);

            if (Vector2.Distance(rb.position, input) <= 0.1f)
            {
                isMove = false;
            }
        }
    }
}
