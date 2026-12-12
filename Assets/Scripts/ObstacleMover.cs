
using UnityEngine;

public class ObstacleMover : MonoBehaviour
{
    [Header("Hướng và khoảng trượt")]
    public Vector3 direction = Vector3.right;   // Right = trượt trái-phải, Forward = trượt tới-lui
    public float distance = 4f;                 // Khoảng trượt mỗi bên so với vị trí ban đầu
    public float speed = 2f;                    // Tốc độ trượt

    [Header("Tùy chọn")]
    public bool randomStartOffset = true;       // Mỗi vật cản bắt đầu ở pha khác nhau

    private Vector3 startPosition;
    private float timeOffset;

    void Start()
    {
        startPosition = transform.position;
        direction = direction.normalized;
        timeOffset = randomStartOffset ? Random.Range(0f, 10f) : 0f;
    }

    void Update()
    {
        float offset = Mathf.PingPong((Time.time + timeOffset) * speed, distance * 2f) - distance;
        transform.position = startPosition + direction * offset;
    }
}