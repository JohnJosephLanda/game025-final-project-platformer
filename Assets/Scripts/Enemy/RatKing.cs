using UnityEngine;
using UnityEngine.Rendering.Universal;

public class RatKing : MonoBehaviour
{
    private bool isInLight;
    public float lightCheckRaduis;
    public LayerMask whatIsLight;
    public Transform lightCheck;
    public Light2D headLight;
    private GameObject target;
    private float recoverTime = -10;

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
            headLight.intensity = ((lightLevel * 2.0f) / neededLight);
        }

        if (isInLight && Vector2.Distance(transform.position, target.transform.position) < 3)
        {
            lightLevel++;
            headLight.intensity = ((lightLevel * 2.0f) / neededLight);
            recoverTime = 1.0f;
        }

        if (lightLevel >= neededLight)
        {
            lightLevel = 0;
            phase++;
            print(phase);
        }
    }

    public void death()
    {
        rat.SetActive(false);
        exit.SetActive(false);
    }
}
