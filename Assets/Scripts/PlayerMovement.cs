using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float gravity = -9.81f;
    public float jumpForce = 5f;        // MỚI: vận tốc bật lên khi nhảy

    private CharacterController controller;
    private Vector3 velocity;

    private bool isGrounded;            // MỚI: kiểm tra đang chạm đất
    private bool isGameOver = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (isGameOver) return;

        // MỚI: kiểm tra chạm đất
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // Di chuyển ngang
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * speed * Time.deltaTime);

        // MỚI: nhấn Space để nhảy (chỉ nhảy khi đang chạm đất)
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            velocity.y = jumpForce;
        }

        // Trọng lực
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    // Va chạm dành cho CharacterController
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Obstacle"))
        {
            HandleGameOver();
        }
    }

    // MỚI: chỉ được gọi nếu Player có thêm Rigidbody (xem lưu ý bên dưới)
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            HandleGameOver();
        }
    }

    // Gom xử lý thua vào một chỗ để không bị gọi hai lần
    private void HandleGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        GameOver gameOver = FindAnyObjectByType<GameOver>();
        if (gameOver != null)
        {
            gameOver.EndGame();
        }
    }
}