using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;       // Nhân vật cần đi theo
    public Vector3 offset;         // Khoảng cách giữ nguyên giữa Camera và Player

    void Start()
    {
        // Tự động tính khoảng cách ban đầu bạn đã đặt trong Scene
        if (player != null)
        {
            offset = transform.position - player.position;
        }
    }

    void LateUpdate()
    {
        // Cập nhật vị trí Camera theo Player sau khi Player đã di chuyển xong
        if (player != null)
        {
            transform.position = player.position + offset;
        }
    }
}
