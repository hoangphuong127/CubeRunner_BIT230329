using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    // Tốc độ di chuyển khai báo bằng [SerializeField] để chỉnh được trong Inspector mà vẫn giữ private
    [SerializeField] private float speed = 6f;

    private Rigidbody2D rb;
    private Vector2 movement;
    private bool hasLoggedMove = false;
    private int score = 0;
    private int totalCoins = 5;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Debug.Log("Level1 da bat dau! Player san sang.");
    }

    // Update() được gọi tự động mỗi khung hình (frame)
    void Update()
    {
        // Đọc tín hiệu từ bàn phím qua Input.GetAxis (WASD hoặc phím mũi tên)
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");

        // Dự phòng đọc phím trực tiếp nếu trục Input chưa nhận
        if (moveX == 0f)
        {
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) moveX = -1f;
            else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) moveX = 1f;
        }
        if (moveY == 0f)
        {
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) moveY = -1f;
            else if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) moveY = 1f;
        }

        // Hỗ trợ nghiêng máy trên Android (A9)
        if (moveX == 0f && moveY == 0f && Input.acceleration.sqrMagnitude > 0.01f)
        {
            moveX = Input.acceleration.x * 2f;
            moveY = Input.acceleration.y * 2f;
        }

        // Tạo Vector2 hướng di chuyển
        movement = new Vector2(moveX, moveY);
        if (movement.magnitude > 1f)
        {
            movement.Normalize();
        }

        // Ghi log 1 lần khi Player bắt đầu di chuyển để kiểm tra trên Logcat
        if (movement != Vector2.zero && !hasLoggedMove)
        {
            Debug.Log("Player dang di chuyen!");
            hasLoggedMove = true;
        }
    }

    // FixedUpdate xử lý di chuyển vật lý ổn định kết hợp Time.fixedDeltaTime
    void FixedUpdate()
    {
        if (rb != null)
        {
            rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
        }
        else
        {
            transform.Translate(movement * speed * Time.deltaTime);
        }
    }

    // Phần B: Chạm vào Coin (Collider 2D đặt Is Trigger) để ăn Coin và tăng điểm
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name.StartsWith("Coin"))
        {
            score++;
            Debug.Log("Da an Coin! Diem hien tai: " + score + "/" + totalCoins);
            Destroy(other.gameObject);
        }
    }

    // Hiển thị điểm số và màn hình chiến thắng (Phần B)
    void OnGUI()
    {
        GUIStyle scoreStyle = new GUIStyle(GUI.skin.label);
        scoreStyle.fontSize = 26;
        scoreStyle.fontStyle = FontStyle.Bold;
        scoreStyle.normal.textColor = Color.white;
        GUI.Label(new Rect(25, 20, 320, 45), "Score: " + score + " / " + totalCoins, scoreStyle);

        if (score >= totalCoins)
        {
            GUIStyle winBox = new GUIStyle(GUI.skin.box);
            winBox.fontSize = 26;
            winBox.fontStyle = FontStyle.Bold;
            winBox.alignment = TextAnchor.UpperCenter;
            GUI.Box(new Rect(Screen.width / 2f - 200, Screen.height / 2f - 85, 400, 170), "\nCHUC MUNG! BAN DA THANG!", winBox);

            GUIStyle btnStyle = new GUIStyle(GUI.skin.button);
            btnStyle.fontSize = 20;
            if (GUI.Button(new Rect(Screen.width / 2f - 95, Screen.height / 2f + 10, 190, 48), "Quay ve Menu", btnStyle))
            {
                SceneManager.LoadScene("Menu");
            }
        }
    }
}
