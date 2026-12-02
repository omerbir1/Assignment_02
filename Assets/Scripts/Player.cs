using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public float speed = 4.0f;
    
    private static string EnemyTag = "Enemy";
    private static string IsWalking = "IsWalking";
    private static string Sword1 = "Sword1";
    private static string Sword1state = "Sword1";
    private bool isAttacking = false;
    public GameObject sword;
    
    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private Animator animator;
    
    Vector2 movement = Vector2.zero;

    private float OriginalScaleX = 0;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        OriginalScaleX = transform.localScale.x;

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        HandleSword();

        HandleMovement();

    }
    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + Time.fixedDeltaTime * speed * movement);
    }
    public static bool IsAnimationFinished(Animator animator, string animationName)
    {
        if (animator ==  null) return true;

        // get current state
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.IsName(animationName))
        {
            // check if state finished
            return stateInfo.normalizedTime >= 1.0f;
        }

        return true;
    }

    void HandleSword()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && !isAttacking)
        {
            isAttacking = true;
            animator.SetTrigger(Sword1);
            sword.SetActive(true);
        }
    }
    public void OnAttackFinished()
    {
        isAttacking = false;
        sword.SetActive(false);
    }
    void HandleMovement()
    {
        if (!isAttacking)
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
                transform.localScale = new Vector3(-OriginalScaleX, transform.localScale.y, transform.localScale.z);
            else if (movement.x > 0)
                transform.localScale = new Vector3(OriginalScaleX, transform.localScale.y, transform.localScale.z);
        }
        else
        {
            movement = Vector2.zero; 
            animator.SetBool(IsWalking, false);
        }
        
        

    }
}
