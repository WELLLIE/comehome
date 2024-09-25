using UnityEngine;

public class PlayerControler : MonoBehaviour
{
    public float moveSpeed = 5f; // 移动速度

    private Rigidbody2D rb;
    private Vector2 movement;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // 获取输入
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");

        // 设置移动方向
        movement = new Vector2(moveX, moveY).normalized;

        //保持不转动
        this.transform.rotation = new Quaternion(0, 0, 0,0);
    }

    void FixedUpdate()
    {
        // 应用移动
        rb.velocity = movement * moveSpeed;
    }
}