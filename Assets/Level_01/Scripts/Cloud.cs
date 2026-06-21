using UnityEngine;

public class CloudDrift : MonoBehaviour
{
    private float speed;
    public float minSpeed = 0.5f;
    public float maxSpeed = 2f;
    public float resetPositionX = -20f;
    public float startPositionX = 20f;

    void Start()
    {
        // Each cloud gets random speed
        speed = Random.Range(minSpeed, maxSpeed);
    }

    void Update()
    {
        transform.Translate(Vector2.left * speed * Time.deltaTime);

        if (transform.position.x < resetPositionX)
        {
            Vector3 pos = transform.position;
            pos.x = startPositionX;
            transform.position = pos;
        }
    }
}
