using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 7f;
    public float jumpForce = 12f;
    private Rigidbody2D rb;
    private float moveInput;

    public bool isGrounded;
    public Transform groundCheck; // Karakterin alt�na koydu�un bo� obje
    public float checkRadius = 0.3f;
    public LayerMask groundLayer; // Zeminlerin oldu�u katman

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);

        if (isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = Vector2.up * jumpForce;
        }
    }
}