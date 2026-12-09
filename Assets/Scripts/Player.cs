using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator animator;
    private Health health;
    
    public Vector2 minBounds = new Vector2(-8f, -4f); 
    public Vector2 maxBounds = new Vector2(8f, 1f);  
    public float speed = 4.0f;
    private float originalScaleX = 0;
    private bool isAttacking = false;
    private bool takingHit = false;
    private Vector2 movement = Vector2.zero;
    
    private static string IsWalking = "IsWalking";
    private static string Attack = "Attack";
    private static string TakeHit = "TakeHit";
    private static string Die = "Die";
    void Awake()
    {
        originalScaleX = transform.localScale.x;
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.Log("Player Rigidbody2D was missing, adding one");
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
        health = GetComponent<Health>();
        if (health == null)
        {
            Debug.Log("Player Health was missing, adding one");
            health = gameObject.AddComponent<Health>();
        }
        animator = GetComponent<Animator>();
        if ( animator == null)
        {
            Debug.Log("Player missing Animator, adding one");
            animator = gameObject.AddComponent<Animator>();
        }
    }

    void Update()
    {
        HandleAttack();
        HandleMovement();
    }
    private void FixedUpdate()
    {
        Vector2 nextPosition = rb.position + movement * speed * Time.fixedDeltaTime;
        nextPosition.x = Mathf.Clamp(nextPosition.x, minBounds.x, maxBounds.x);
        nextPosition.y = Mathf.Clamp(nextPosition.y, minBounds.y, maxBounds.y);
        rb.MovePosition(nextPosition);
    }

    void HandleAttack()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && !isAttacking && !takingHit)
        {
            isAttacking = true;
            animator.SetTrigger(Attack);
        }
    }
    public void OnAttackFinished()
    {
        isAttacking = false;
    }
    void HandleMovement()
    {
        if (!isAttacking && !takingHit)
        {
            movement = Vector2.zero;

            var dValue = Keyboard.current.dKey.value;
            var aValue = Keyboard.current.aKey.value;
            var wValue = Keyboard.current.wKey.value;
            var sValue = Keyboard.current.sKey.value;
        
            movement += dValue * Vector2.right;
            movement += aValue * Vector2.left;
            movement += wValue * Vector2.up;
            movement += sValue * Vector2.down;
            animator.SetBool(IsWalking, movement.sqrMagnitude > 0);
            
            if (movement.x < 0)
                transform.localScale = new Vector3(-originalScaleX, transform.localScale.y, transform.localScale.z);
            else if (movement.x > 0)
                transform.localScale = new Vector3(originalScaleX, transform.localScale.y, transform.localScale.z);
        }
        else
        {
            movement = Vector2.zero; 
            animator.SetBool(IsWalking, false);
        }
    }
    
    public void HandleTakeHit()
    {
        animator.SetTrigger(TakeHit);
        takingHit = true;
    }
    
    public void OnTakeHitFinished()
    {
        if (health.IsDead())
        {
            animator.SetTrigger(Die);
        }
        else
        {
            takingHit = false;
        }
       
    }
    public void OnDieFinished()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.ShowLose();
        Time.timeScale = 0f;
    }
}
