using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyMoveTimed : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private float leftLimit = -6f;
    [SerializeField] private float rightLimit = 6f;

    private Rigidbody2D rb;
    private float direction = 1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(direction * speed, 0f);

        if (transform.position.x >= rightLimit)
        {
            direction = -1f;
        }
        else if (transform.position.x <= leftLimit)
        {
            direction = 1f;
        }
    }
}