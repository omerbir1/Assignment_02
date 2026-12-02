using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Skeleton : MonoBehaviour
{
    public float speed = 1f;
    public float health = 100f;
    public float attackDistanceX = 1.5f; 
    public float verticalAlignmentThreshold = 0.15f;
    public float yOffset = 0f;
    private Rigidbody2D rb;
    private Collider2D col;
    private Animator animator;
    private GameObject player;
    private Vector2 direction = Vector2.zero;
    private static string IsWalking = "IsWalking";
    private static string die = "Die";
    private static string takeHit = "TakeHit";
    private static string PlayerTag = "Player";
    private float OriginalScaleX = 0;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
        OriginalScaleX = transform.localScale.x;
        player = GameObject.FindGameObjectWithTag(PlayerTag);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        HandleMovement();
    }

    void FixedUpdate()
    {
        
        rb.MovePosition(rb.position + Time.fixedDeltaTime * direction * speed );
    }

    void HandleMovement()
    {
        float distanceToPlayerX = player.transform.position.x - transform.position.x;
        if (distanceToPlayerX < 0)
            transform.localScale = new Vector3(-OriginalScaleX, transform.localScale.y, transform.localScale.z);
        else if (distanceToPlayerX > 0)
            transform.localScale = new Vector3(OriginalScaleX, transform.localScale.y, transform.localScale.z);
        float side;
        if (transform.position.x < player.transform.position.x) {side = -1f;}
        else {side = 1f;}
        float targetY = player.transform.position.y + yOffset;
            
        Vector2 targetPosition = new Vector2(player.transform.position.x + (side * attackDistanceX), targetY);
        float distanceToTarget = Vector2.Distance(transform.position, targetPosition);
        float diffY = Mathf.Abs(targetY - transform.position.y);
        if (distanceToTarget > 0.1f || diffY > verticalAlignmentThreshold)
        {
            direction = (targetPosition - (Vector2)transform.position).normalized;
            animator.SetBool(IsWalking, true);
        }
        else
        {
            direction = Vector2.zero;
            animator.SetBool(IsWalking, false);
        }
    }

    public void TakeDamage(float damage)
    {
        health-=damage;
        animator.SetTrigger(takeHit);
        
    }
    public void OnTakeHitFinished()
    {
        if (health <= 0)
        {
            animator.SetTrigger(die);
        }
    }
    public void OnDieFinished()
    {
        if (col != null) col.enabled = false;
        if (rb != null) rb.simulated = false;
        direction = Vector2.zero;
        this.enabled = false;
    }
    
}
