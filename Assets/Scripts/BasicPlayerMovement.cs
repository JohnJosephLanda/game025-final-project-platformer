using System;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;
// using UnityEditor.Experimental.GraphView;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;

public class BasicPlayerMovement : MonoBehaviour
{
    public LayerMask whatIsGround;
    public bool isGrounded;
    public Transform groundCheck;
    public float groundCheckRadius;
    public float jumpSpeed;
    private Rigidbody2D myRigidBody;
    public float moveSpeed = 0f;
    public float dashSpeed;
    private bool doubleJump = false;
    public bool doubleJumpUnlocked = true;
    public bool dashUnlocked = true;
    private float dashCoolDown;
    private int state = 0;
    public float playerScale = 0.4f;

    private int sanity = 100;
    private float accerate = 0.8f;

    private Animator myAnim;
    private SpriteRenderer mySprite;
    private Light2D playerFlashlight;

    private float knockbackDuration;
    private float knockbackAmount;
    public float iFrames = 0;

    public Image deathScreen;
    private Collider2D myCollider;
    private bool death;
    public Image sanityBar;
    public Sprite[] sanitySprite = new Sprite[11];

    private GameManager gameManager;

    [SerializeField] private GameObject[] spawnLocationObjects;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        myRigidBody = GetComponent<Rigidbody2D>();
        myAnim = GetComponent<Animator>();
        mySprite = GetComponent<SpriteRenderer>();
        myCollider = GetComponent<Collider2D>();
        playerFlashlight = GetComponent<Light2D>();

        if (spawnLocationObjects.Length <= 0)
        {
            throw new ArgumentNullException("Must have at least one spawn location for the player.");
        }
    }

    void Start()
    {
        SetGameManagerDependency();
    }

    public void SetGameManagerDependency()
    {
        this.gameManager = FindObjectsByType<GameManager>(FindObjectsSortMode.None)[0]; // should only have one game manager at start
        Scene currentScene = SceneManager.GetActiveScene();
        gameManager.EnterSceneChecklist(currentScene.name, gameManager.GetRespawnLocation());
    }






    // Update is called once per frame
    void FixedUpdate()
    {
        myAnim.SetFloat("Speed", Mathf.Abs(myRigidBody.linearVelocity.x));
        myAnim.SetFloat("VertSpeed", myRigidBody.linearVelocity.y);
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, whatIsGround);
        myAnim.SetBool("IsGrounded", isGrounded);

        if (state == 0)
        {
            if (Input.GetAxisRaw("Horizontal") > 0f)
            {
                if (myRigidBody.linearVelocityX < moveSpeed)
                    myRigidBody.linearVelocity = new Vector2((Mathf.Abs(myRigidBody.linearVelocityX) + accerate), myRigidBody.linearVelocity.y);  
                else 
                    myRigidBody.linearVelocity = new Vector2(moveSpeed, myRigidBody.linearVelocity.y);
                transform.localScale = new Vector2(playerScale, playerScale);
            }
            else if (Input.GetAxisRaw("Horizontal") < 0f)
            {
                if (myRigidBody.linearVelocityX > -moveSpeed)
                    myRigidBody.linearVelocity = new Vector2((-Mathf.Abs(myRigidBody.linearVelocityX) - accerate), myRigidBody.linearVelocity.y);  
                else 
                    myRigidBody.linearVelocity = new Vector2(-moveSpeed, myRigidBody.linearVelocity.y);
                transform.localScale = new Vector2(-playerScale, playerScale);

            }
            else if (state != 3)
            {
                myRigidBody.linearVelocity = new Vector2(0f, myRigidBody.linearVelocity.y);
            }
        }
    }

    void Update()
    {
        myAnim.SetBool("DoubleJump", false);
        // game manager glitch fixes
        if (gameManager == null)
        {
            SetGameManagerDependency(); 
            Scene currentScene = SceneManager.GetActiveScene();
            gameManager.SceneRespawnSetup(currentScene.name, gameManager.GetRespawnLocation());
            gameManager.EnterSceneChecklist(currentScene.name, gameManager.GetRespawnLocation());
        }

        // standard update movement
        if (state == 0 || state == 1)
        {
            if (isGrounded)
                doubleJump = true;

            if (Input.GetButtonDown("Jump") && (isGrounded || (doubleJump && doubleJumpUnlocked)))
            {
                if (!isGrounded)
                {
                    doubleJump = false;
                    myAnim.SetBool("DoubleJump", true);
                }
                myRigidBody.linearVelocity = new Vector2(myRigidBody.linearVelocity.x, jumpSpeed);
            }
        }

        if (state == 0)
        {
            if (Input.GetButtonDown("Dash") && dashUnlocked && dashCoolDown <= 0)
            {
                state = 1;
                StartCoroutine(Dash());
            }
        }

        if (iFrames > 0)
            iFrames -= Time.deltaTime;
        if (dashCoolDown > 0)
            dashCoolDown -= Time.deltaTime;
    }

    private IEnumerator Dash()
    {
        myAnim.SetBool("Dash", true);
        myRigidBody.linearVelocity = new Vector2((dashSpeed * transform.localScale.x), 0);  
        myRigidBody.gravityScale = 0;
        yield return new WaitForSeconds(0.6f);
        myAnim.SetBool("Dash", false);
        myRigidBody.gravityScale = 2;
        state = 0;
        dashCoolDown = 1;
    }
    
    public void TakeDamage(int damage)
    {
        sanity -= damage;
        if (sanity <= 0)
            sanityBar.sprite = sanitySprite[0];
        else
            sanityBar.sprite = sanitySprite[((sanity / 10))];
        iFrames = 1f;
        if (sanity <= 0)
            Death();
    }

    public void Death()
    {
        death = true;
        state = 3;
        StartCoroutine(Dieing());
        myCollider.enabled = false;
        myRigidBody.gravityScale = 0;
        transform.localScale = new Vector2(-playerScale, playerScale);
        myRigidBody.linearVelocity = new Vector2(0, 10);
        gameManager.ResetSanity();
    }






    public bool ItemUnlock(ItemEnum item)
    {
        if (item == ItemEnum.doubleJump)
        {
            return EnableDoubleJump();
        }
        if (item == ItemEnum.dash)
        {
            return EnableDash();
        }
        if (item == ItemEnum.flashlightBuff)
        {
            return EnableDash();
        }
        
        return false;
    }




    public bool EnableDoubleJump()
    {
        doubleJumpUnlocked = true;
        return doubleJumpUnlocked;
    }
    
    public bool EnableDash()
    {
        dashUnlocked = true;
        return dashUnlocked;
    }



    public bool DisableDoubleJump()
    {
        doubleJumpUnlocked = false;
        return !doubleJumpUnlocked; // should be true if code works
    }
    
    public bool DisableDash()
    {
        dashUnlocked = false;
        return !dashUnlocked; // should be true if code works
    }


    public bool ChangeFlashlightSize()
    {
        playerFlashlight.pointLightInnerAngle += 10f;
        playerFlashlight.pointLightOuterAngle += 10f;
        return true;
    }






    public void startKnockback(float duration, float amount, int where)
    {
        knockbackDuration = duration;
        knockbackAmount = amount;
        state = 2;
        mySprite.color = new Color(0.9f, 0.5f, 0.5f, 1);
        StartCoroutine(knockBack(where));
    }

    private IEnumerator knockBack(int direction)
    {
        if (!isGrounded)
            knockbackAmount *= 2;
        myRigidBody.linearVelocity = new Vector2((direction * knockbackAmount), 3);  
        for (int i = 0; i < 4; i++)
        {
            yield return new WaitForSeconds(knockbackDuration * 0.25f);
            myRigidBody.linearVelocity = new Vector2((myRigidBody.linearVelocity.x - (knockbackAmount * 0.125f * direction) ), myRigidBody.linearVelocity.y);  
        }
        if (!death)
            state = 0;
        mySprite.color = new Color(1, 1, 1, 1);
    }

    private IEnumerator Dieing()
    {
        for (int i = 0; i < 16; i++)
        {
            deathScreen.color = new Color(0, 0, 0, (i / 10.0f));
            yield return new WaitForSeconds(0.05f);
        }
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }








    public void SpawnToCorrectLocation()
    {
        int spawnLocation = gameManager.GetRespawnLocation();
        transform.position = spawnLocationObjects[spawnLocation].transform.position;
    }









    /*
    
    getter and setter methods

    */

    public void SetFlashlightSize(float innerAngle, float outerAngle)
    {
        playerFlashlight.pointLightInnerAngle = innerAngle;
        playerFlashlight.pointLightOuterAngle = outerAngle;
    }

    public void SetAbilities(bool doubleJump, bool dash)
    {
        doubleJumpUnlocked = doubleJump;
        dashUnlocked = dash;
    }

    public void SetSanity(int newSanity)
    {
        if (newSanity % 10 != 0)
        {
            throw new ArgumentException("newSanity must be a multiple of 10");
        }
        this.sanity = newSanity;
        sanityBar.sprite = sanitySprite[((sanity / 10))];
    }

    public void SetGameManager(GameManager gameManager)
    {
        this.gameManager = gameManager;
    }





    public float GetFlashlightInnerAngle()
    {
        return playerFlashlight.pointLightInnerAngle;
    }

    public float GetFlashlightOuterAngle()
    {
        return playerFlashlight.pointLightOuterAngle;
    }

    public bool GetDoubleJumpUnlocked()
    {
        return doubleJumpUnlocked;
    }

    public bool GetDashUnlocked()
    {
        return dashUnlocked;
    }

    public int GetSanity()
    {
        return sanity;
    }
}