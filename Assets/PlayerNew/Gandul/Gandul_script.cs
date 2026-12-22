using Unity.VisualScripting;
using UnityEditor.Callbacks;
using UnityEngine;

public class Gandul_script : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float moveSpeed = 5f;
    public float jump_force = 10f;
    private int direction = 1;
    private float frontOffset = 0.11f * 10f;
    private float probeDistance = 0.08f * 10f;
    private int tries = 5;

    public LayerMask wallLayer;
    public Rigidbody2D rb;
    public SpriteRenderer light_sprite;

    // Update is called once per frame
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        Vector2 moveDir = direction == 1 ? Vector2.right : Vector2.left;
        Vector2 origin = (Vector2)transform.position + moveDir * frontOffset;

        RaycastHit2D hit = Physics2D.Raycast(origin, moveDir, probeDistance, wallLayer);
        if (hit.collider != null)
        {
            if (tries >= 0)
            {
                rb.linearVelocityY = jump_force; 
                tries -= 1;  
                transform.Translate(moveDir * moveSpeed * -1 * 0.07f);
                print("Collided!");
            }
            else
            {
                Flip();
                moveDir = direction == 1 ? Vector2.right : Vector2.left;
                tries = 5;
            }
        }

        transform.Translate(moveDir * moveSpeed * Time.deltaTime);
    }

    private void Flip()
    {
        direction *= -1;
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * direction;
        transform.localScale = scale;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, frontOffset*10);
    }
}