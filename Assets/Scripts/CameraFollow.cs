using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public GameObject target;
    public float followSpeed;
    private float toPlayer = 0;

    void Start()
    {
        this.transform.position = target.transform.position; // ensures camera starts on the player
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        toPlayer = Vector2.Distance(transform.position, target.transform.position);
        followSpeed = Vector3.Magnitude(target.GetComponent<Rigidbody2D>().linearVelocity);
        if (toPlayer > 2)
            followSpeed = toPlayer * 1;
        else 
            followSpeed *= 1f;
        transform.position = Vector2.MoveTowards(transform.position , target.transform.position , followSpeed * Time.deltaTime);
        transform.position = new Vector3(transform.position.x, transform.position.y, -10);
    }
}
