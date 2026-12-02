using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;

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
    private float lightRatio = 1.1f;

    private int lightLevel;
    public int neededLight;
    private int phase;
    public GameObject rat;
    public GameObject exit;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        target = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {
        isInLight = Physics2D.OverlapCircle(lightCheck.position, lightCheckRaduis, whatIsLight);

        if (lightLevel > 0)
            recoverTime -= Time.deltaTime;
        if (recoverTime <= 0 && recoverTime > -5)
        {
            lightLevel -= 30;
            recoverTime = 1.0f;
            if (lightLevel < 0)
            {
                lightLevel = 0;
                recoverTime = -10;
            }
            headLight.intensity = ((lightLevel * lightRatio) / neededLight);
        }

        if (isInLight && Vector2.Distance(transform.position, target.transform.position) < 3 && !invuln)
        {
            lightLevel++;
            headLight.intensity = ((lightLevel * lightRatio) / neededLight);
            recoverTime = 1.0f;
        }

        if (lightLevel >= neededLight)
        {
            lightLevel = 0;
            headLight.intensity = ((lightLevel * lightRatio) / neededLight);
            neededLight += 500;
            phase++;
            print(phase);
            StartCoroutine(changePhase());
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
        yield return new WaitForSeconds(1.0f);
        invuln = false;
        noAttack = false;
    }
}
