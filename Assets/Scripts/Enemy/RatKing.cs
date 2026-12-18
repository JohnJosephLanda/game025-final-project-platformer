using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;
using Unity.Mathematics;

public class RatKing : MonoBehaviour
{
    private bool isInLight;
    public float lightCheckRaduis;
    public LayerMask whatIsLight;
    public Transform lightCheck;
    public Light2D headLight;
    private GameObject target;
    private float recoverTime = -10;
    private bool invuln = false;
    private bool noAttack = false;
    private float lightRatio = 3f;
    private float attackOnCooldown;
    public float attackCooldownAmount;
    
    private bool inSweepRange;
    public Transform playerCheck;
    public float checkRaduis;
    public LayerMask whatIsPlayer;
    public GameObject sweep;
    private Animator myAnim;


    private float lightLevel;
    public float neededLight;
    private int phase;
    public GameObject rat;
    public GameObject exit;
    public GameObject[] summons;
    public GameObject orb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        target = GameObject.Find("Player");
        myAnim = this.GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        inSweepRange = Physics2D.OverlapCircle(playerCheck.position, checkRaduis, whatIsPlayer);
        isInLight = Physics2D.OverlapCircle(lightCheck.position, lightCheckRaduis, whatIsLight);
        attackOnCooldown -= Time.deltaTime;

        if (lightLevel > 0)
            recoverTime -= Time.deltaTime;
        if (recoverTime <= 0 && recoverTime > -5)
        {
            lightLevel -= (2 * Time.deltaTime);
            recoverTime = 1.0f;
            if (lightLevel < 0)
            {
                lightLevel = 0;
                recoverTime = -10;
            }
            headLight.intensity = ((lightLevel * lightRatio) / neededLight);
        }

        if (isInLight && Vector2.Distance(transform.position, target.transform.position) < 3.0f && !invuln)
        {
            lightLevel += Time.deltaTime;
            headLight.intensity = ((lightLevel * lightRatio) / neededLight);
            recoverTime = 4.5f;
        }

        if (lightLevel >= neededLight)
        {
            lightLevel = 0;
            headLight.intensity = ((lightLevel * lightRatio) / neededLight);
            neededLight *= 1.25f;
            phase++;
            print(phase);
            StartCoroutine(changePhase());
        }

        if (attackOnCooldown <= 0 && !noAttack)
        {
            int extraTemp = UnityEngine.Random.Range(0, 4);
            if (inSweepRange && extraTemp > 0)
            {
                noAttack = true;
                StartCoroutine(SweepAttack());
            }
            else
            {
                myAnim.SetBool("Attack1", true);
                StartCoroutine(endAnim());
                attackOnCooldown = attackCooldownAmount;
            }
        }
    }

    public void death()
    {
        rat.SetActive(false);
        exit.SetActive(false);
    }

    private IEnumerator changePhase()
    {
        invuln = true;
        noAttack = true;
        if (phase <= summons.Length && summons[phase - 1] != null)
            summons[phase - 1].SetActive(true);
        if (phase == 3)
            death();
        yield return new WaitForSeconds(3.0f);
        attackCooldownAmount -= (attackCooldownAmount * 0.15f);
        invuln = false;
        noAttack = false;

        if (phase == 2)
        {
            MakeChanglingsAngry();
        }
    }

    private IEnumerator SweepAttack()
    {
        yield return new WaitForSeconds(0.5f);
        sweep.SetActive(true);
        yield return new WaitForSeconds(0.3f);
        sweep.SetActive(false);
        attackOnCooldown = attackCooldownAmount;
        noAttack = false;
    }

    private IEnumerator endAnim()
    {
        yield return new WaitForSeconds(0.6f);
        GameObject instantiatedObject = Instantiate(orb, this.transform);
        Rigidbody2D temp = instantiatedObject.GetComponent<Rigidbody2D>();
        LimitLifeSpan timer = instantiatedObject.GetComponent<LimitLifeSpan>();
        float moreTemp = UnityEngine.Random.Range(-1f, 1f);
        if (moreTemp >= 0)
            temp.linearVelocity = new Vector2(UnityEngine.Random.Range(3.0f, 8.0f), UnityEngine.Random.Range(15.0f, 20.0f));
        else 
            temp.linearVelocity = new Vector2(-UnityEngine.Random.Range(3.0f, 8.0f), UnityEngine.Random.Range(15.0f, 20.0f));
        timer.setLifeSpan(10.0f);
        myAnim.SetBool("Attack1", false);
    }





    private void MakeChanglingsAngry()
    {
        ChangingControler[] changeControllerScripts = FindObjectsByType<ChangingControler>(FindObjectsSortMode.None);
        for (int i = 0; i < changeControllerScripts.Length; i++)
        {
            changeControllerScripts[i].SetAlwaysAngry(true);
        }
    }




    public void SetPhase(int phase)
    {
        this.phase = phase;
        for (int i = 0; i < phase-1; i++)
        {
            if (i < summons.Length && summons[i] != null)
                summons[i].SetActive(true);
        }
    }
}
