using UnityEngine;
using System.Collections;
using UnityEngine.Tilemaps;

public class ChangingControler : MonoBehaviour
{
    private bool isInLight;
    public float lightCheckRaduis;
    public LayerMask whatIsLight;
    public Transform lightCheck;
    public GameObject happyVisual;
    public GameObject angryVisual;
    public int moveSpeed;
    public float extraLightDuration;
    [SerializeField] private bool extraLight = false;
    private GameObject target;
    private Rigidbody2D myRigidBody;
    public float accerate;
    public float scale;
    public Collider2D hornDamageBox;

    private bool playerInRange;
    public float plyaerCheckRaduis;
    public LayerMask whatIsPlayer;
    public Transform playerCheck;
    private float attackOnCooldown;
    public float attackCooldownAmount;
    public Animator myAnim;
    public float attackSpeed;
    private bool inAttack = false;

    public float respawnX;
    public float respawnY;

    public LayerMask whatIsGround;
    public Transform groundCheck;
    public float groundCheckRadius;
    private bool groundAhead;
    private bool wallAhead;
    public Transform wallCheck;
    public float wallCheckRaduis;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRigidBody = GetComponent<Rigidbody2D>();
        target = GameObject.Find("Player");
        respawnX = this.transform.position.x;
        respawnY = this.transform.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        groundAhead = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, whatIsGround);
        wallAhead = Physics2D.OverlapCircle(wallCheck.position, wallCheckRaduis, whatIsGround);
        isInLight = Physics2D.OverlapCircle(lightCheck.position, lightCheckRaduis, whatIsLight);
        if (isInLight)
        {
            angryVisual.SetActive(true);
            happyVisual.SetActive(false);
            hornDamageBox.enabled = true;
        }
        else if (!isInLight && angryVisual.activeSelf && extraLight == false)
        {
            extraLight = true;
            StartCoroutine(bonusAngry());
        }

        if (attackOnCooldown > 0)
            attackOnCooldown -= Time.deltaTime;
        
        if (isInLight || extraLight)
        {
            playerInRange = Physics2D.OverlapCircle(playerCheck.position, plyaerCheckRaduis, whatIsPlayer);
            if (playerInRange && attackOnCooldown <= 0 && !inAttack)
            {
                inAttack = true;
                myAnim.SetBool("InAttack", true);
                StartCoroutine(attack(false));
            }


            if (target.transform.position.x >= transform.position.x && !inAttack)
            {
                if (myRigidBody.linearVelocityX < moveSpeed)
                    myRigidBody.linearVelocity = new Vector2((Mathf.Abs(myRigidBody.linearVelocityX) + accerate), myRigidBody.linearVelocity.y);  
                else 
                    myRigidBody.linearVelocity = new Vector2(moveSpeed, myRigidBody.linearVelocity.y);
                transform.localScale = new Vector2(-scale, scale);
            }
            else if (target.transform.position.x <= transform.position.x && !inAttack)
            {
                if (myRigidBody.linearVelocityX > -moveSpeed)
                    myRigidBody.linearVelocity = new Vector2((-Mathf.Abs(myRigidBody.linearVelocityX) - accerate), myRigidBody.linearVelocity.y);  
                else 
                    myRigidBody.linearVelocity = new Vector2(-moveSpeed, myRigidBody.linearVelocity.y);
                transform.localScale = new Vector2(scale, scale);
            }

            if (!inAttack && (wallAhead || !groundAhead))
            {
                inAttack = true;
                myAnim.SetBool("InAttack", true);
                if (!groundAhead)
                    StartCoroutine(attack(false));
                else 
                    StartCoroutine(attack(false));
            }
        }
    }

    private IEnumerator bonusAngry()
    {
        yield return new WaitForSeconds(extraLightDuration);
        if (!isInLight)
        {
            angryVisual.SetActive(false);
            happyVisual.SetActive(true);
            hornDamageBox.enabled = false;
        }
        extraLight = false;
        myRigidBody.linearVelocity = new Vector2(0, myRigidBody.linearVelocity.y);
    }

    private IEnumerator attack(bool inverse)
    {
        if ((target.transform.position.x >= transform.position.x && !inverse) || (target.transform.position.x <= transform.position.x && inverse))
        {
            myRigidBody.linearVelocity = new Vector2(attackSpeed, (4f + (target.transform.position.y - this.transform.position.y)));
            transform.localScale = new Vector2(-scale, scale);
        }
        else
        {
            myRigidBody.linearVelocity = new Vector2(-attackSpeed, (4f + (target.transform.position.y - this.transform.position.y)));
            transform.localScale = new Vector2(scale, scale);
        }

        yield return new WaitForSeconds(1.5f);
        myAnim.SetBool("FinalAttack", true);
        yield return new WaitForSeconds(0.3f);
        inAttack = false;
        myAnim.SetBool("FinalAttack", false);
        myAnim.SetBool("InAttack", false);
        attackOnCooldown = attackCooldownAmount;

    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<DamagePlayer>() != null && other.GetComponent<TilemapCollider2D>() != null)
        {
            this.transform.position = new Vector2(respawnX, respawnY);
        }
    }

    public void SetAlwaysAngry(bool angry)
    {
        extraLight = angry;
        angryVisual.SetActive(true);
        happyVisual.SetActive(false);
        hornDamageBox.enabled = true;
    }
}
