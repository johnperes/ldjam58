using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; }

    public Light2D light2D;
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    public float moveSpeed;
    public float jumpForce;
    public bool enableDoubleJump = false;
    public int health = 2;
    public GameObject gameOverSign;
    public GameObject[] lifeUI;
    public Transform groundCheck;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private bool jumpPressed;
    private bool clickPressed;
    private Seed currentSeed;
    private bool hasSeed = false;
    private bool unconcious = false;

    private string seedTag = "Seed";
    private float radius = 0.225f;
    public float shootForce = 0f;

    private bool isGrounded = false;
    private bool canDoubleJump = false;

    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // evita duplicatas
            return;
        }
        Instance = this;
        rb = GetComponent<Rigidbody2D>();
    }

    public void OnClick(InputValue value)
    {
        if (value.isPressed)
            clickPressed = true;
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            if (isGrounded)
            {
                Jump();
            }
            else if (enableDoubleJump && canDoubleJump)
            {
                Jump();
                canDoubleJump = false;
            }
        }

    }

    private void Jump()
    {
        if (unconcious) return;

        animator.SetTrigger("jump");
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0); // zera Y pra consistência
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    private void Update()
    {
        if (unconcious) return;

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (isGrounded)
            canDoubleJump = true;
    }

    void FixedUpdate()
    {
        if (unconcious)
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("walk", false);
            return;
        }

        animator.SetBool("walk", moveInput.x != 0);
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);

        if (moveInput.x < 0)
            spriteRenderer.flipX = true;
        else if (moveInput.x > 0)
            spriteRenderer.flipX = false;

        if (clickPressed)
        {
            if (hasSeed == false)
            {
                GameObject nearby = FindNearbyObject();
                if (nearby != null)
                {
                    animator.SetTrigger("mouth");
                    currentSeed = nearby.GetComponent<Seed>();
                    currentSeed.Hide();
                    hasSeed = true;
                }
            }
            else
            {
                animator.SetTrigger("throw");
                currentSeed.Show(
                    transform.position,
                    (spriteRenderer.flipX ? 1f : -1f),
                    shootForce
                );
                hasSeed = false;
            }
        }

        clickPressed = false;
    }

    public GameObject FindNearbyObject()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, radius);
        var result = new System.Collections.Generic.List<GameObject>();
        foreach (var col in colliders)
        {
            if (col.CompareTag(seedTag))
                return col.gameObject;
        }
        return null;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag.Contains("Enemy"))
        {
            EnemyCheck();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag.Contains("Enemy"))
        {
            EnemyCheck();
        }
    }

    public void IncreaseHealth()
    {
        lifeUI[health].SetActive(true);
        health++;
    }

    void EnemyCheck()
    {
        health--;
        lifeUI[health].SetActive(false);
        unconcious = true;
        if (health == 0)
        {
            light2D.intensity = 0.1f;
            gameOverSign.SetActive(true);
        }
        StartCoroutine(ReSpawn());
    }

    private IEnumerator ReSpawn()
    {
        yield return new WaitForSeconds(1f);
        transform.position = Vector3.zero;
        if (health > 0)
            unconcious = false;
    }

    public void Win()
    {
        transform.position = Vector3.zero;
        unconcious = true;
    }
}