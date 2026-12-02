using UnityEngine;

public class LimitLifeSpan : MonoBehaviour
{
    private float lifeSpan = 3;

    // Update is called once per frame
    void Update()
    {
        lifeSpan -= Time.deltaTime;
        if (lifeSpan <= 0)
            Destroy(this.gameObject);
    }

    public void setLifeSpan(float time)
    {
        lifeSpan = time;
    }
}
