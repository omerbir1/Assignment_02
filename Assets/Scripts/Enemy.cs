using System.Collections;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Rigidbody2D rb;
    private Collider2D col;
    private Animator animator;
    private GameObject player;
    private Health health;
    
    public float speed = 1f;
    public float attackRangeX = 1.5f; 
    public float yOffset = 1f;
    public float attackCooldown = 2f;
    
    private Vector2 direction = Vector2.zero;
    private float originalScaleX = 0;
    private bool inRange = false;
    private bool takingHit = false;
    private bool inAttackCoroutine = false;
    
    private Coroutine attackCoroutine;
    
    private static string IsWalking = "IsWalking";
    private static string die = "Die";
    private static string takeHit = "TakeHit";
    private static string attack = "Attack";
    private static string PlayerTag = "Player";
    

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
        originalScaleX = transform.localScale.x;
        player = GameObject.FindGameObjectWithTag(PlayerTag);
        health = GetComponent<Health>();
        
    }

    void Start()
    {
        
    }

    void Update()
    {
        if (takingHit)
        {
            direction = Vector2.zero;
            animator.SetBool(IsWalking, false);
            return;
        }
        HandleMovement();
        //אם אפשר לתקוף תתחיל קרוטינת תקיפה
        if (inRange && !takingHit && !inAttackCoroutine)
        {
            attackCoroutine = StartCoroutine(WaitThenAttack());     
        }
        
    }

    void FixedUpdate()
    {
        
        rb.MovePosition(rb.position + Time.fixedDeltaTime * direction * speed );
    }

    void HandleMovement()
    {
        if (player == null)
            return;
        Vector2 enemyPos = rb.position; 
        Vector2 playerPos = player.transform.position;
        
        //קביעת כיוון
        float distanceToPlayerX = playerPos.x - enemyPos.x;
        float side;
        if (distanceToPlayerX > 0)
        {
            transform.localScale = new Vector3(originalScaleX, transform.localScale.y, transform.localScale.z);
            side = -1f;
        }
        else 
        {
            transform.localScale = new Vector3(-originalScaleX, transform.localScale.y, transform.localScale.z);
            side = 1f;
        }
 
        //בדיקה האם הגיע למיקום הדרוש
        Vector2 targetPosition = new Vector2(playerPos.x + (side * attackRangeX), playerPos.y + yOffset);
        float distanceToTarget = Vector2.Distance(transform.position, targetPosition);
        if (distanceToTarget > 0.1f)
        {
            inRange = false;
            direction = (targetPosition - (Vector2)transform.position).normalized;
            animator.SetBool(IsWalking, true);
        }
        else
        {
            direction = Vector2.zero;
            animator.SetBool(IsWalking, false);
            inRange = true;
        }
    }
    
    private IEnumerator WaitThenAttack()
    {
        inAttackCoroutine = true;
        yield return new WaitForSeconds(attackCooldown);
        if (!takingHit && inRange)
        {
            animator.SetTrigger(attack);
        }
        inAttackCoroutine = false;
    }
        

    public void TakeHit()
    {
        //אם יש קורוטינה תעצור אותה
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
            inAttackCoroutine = false;
        }
        animator.SetTrigger(takeHit);
        takingHit = true;
    }
    
    public void OnTakeHitFinished()
    {
        if (health.IsDead())
        {
            animator.SetTrigger(die);
        }
        else
        {
            takingHit = false;
        }
       
    }
    public void OnDieFinished()
    {
        Destroy(gameObject);
        Time.timeScale = 0f;
        Debug.Log("You Won!");
    }
    
}
