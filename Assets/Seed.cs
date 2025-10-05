using UnityEngine;

public class Seed : MonoBehaviour
{
    public Rigidbody2D rb;
    private string potTag = "Pot";
    private float radius = 0.075f;
    private Vector3 startPosition;

    private void Awake()
    {
        startPosition = transform.position;
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void Show(Vector3 newPosition, float direction, float shootForce)
    {
        gameObject.SetActive(true);
        gameObject.transform.position = newPosition + Vector3.left * 0.2f * direction + Vector3.up * -0.15f;
        rb.AddForce(new Vector2(direction * -1f, 0f) * shootForce, ForceMode2D.Impulse);
    }

    private void Update()
    {
        if (gameObject.activeSelf)
        {
            GameObject nearby = FindNearbyObject();
            if (nearby != null)
            {
                nearby.GetComponent<Pot>().Add();
                Destroy(gameObject);
            }
        }
    }

    public GameObject FindNearbyObject()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, radius);
        var result = new System.Collections.Generic.List<GameObject>();
        foreach (var col in colliders)
        {
            if (col.CompareTag(potTag))
                return col.gameObject;
        }
        return null;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Enemy-Fall")
        {
            ResetSeed();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Enemy-Fall")
        {
            ResetSeed();
        }
    }

    private void ResetSeed()
    {
        rb.linearVelocity = Vector2.zero;
        transform.position = startPosition;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
