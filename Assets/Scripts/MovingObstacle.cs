using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    public float speed = 3f;      // Tốc độ di chuyển
    public float distance = 4f;   // Quãng đường trượt qua lại

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // Tạo chuyển động qua lại mượt mà theo trục X
        float offset = Mathf.PingPong(Time.time * speed, distance) - (distance / 2f);
        transform.position = new Vector3(startPos.x + offset, startPos.y, startPos.z);
    }
}
