using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("��������")]
    public float jumpForce = 5f;          // ���� ������
    public float gravity = -9.8f;         // ��������� ���������� �������

    [Header("��������")]
    public float maxUpAngle = 30f;        // ���� ��� ����� (�����)
    public float maxDownAngle = -90f;     // ���� ��� ������� (����)
    public float rotationSpeed = 5f;      // �������� �������� ��������

    [Header("��������")]
    public Sprite[] wingSprites;          // 3 ����� (������)
    public float frameRate = 0.1f;        // �������� ����� ������

    // ��������� ����������
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private float currentAngle = 0f;
    private float targetAngle = 0f;
    private float animationTimer = 0f;
    private int currentFrame = 0;
    private bool isGameOver = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (rb == null)
            Debug.LogError("�� ������ Rigidbody2D �� �����!");
    }

    void Start()
    {
        // ��������� �������� = 0
        rb.linearVelocity = Vector2.zero;
    }

    void Update()
    {
        if (isGameOver) return;

        // ������ �� �������
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }

        // ��������� �������� (����� ��������)
        UpdateAnimation();

        // ��������� ��������
        UpdateRotation();
    }

    // ������ (��������� ���������� ����� FixedUpdate ��� ���������)
    void FixedUpdate()
    {
        if (isGameOver) return;

        // ��������� ����������
        rb.linearVelocity += Vector2.up * gravity * Time.fixedDeltaTime;
        // ������������ ������������ �������� ������� (����� �� �������)
        if (rb.linearVelocity.y < -15f)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -15f);
    }

    // ---- ������ ----
    public void Jump()
    {
        if (isGameOver) return;

        // ���������� ������������ �������� � ����� ������� �����
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.linearVelocity += Vector2.up * jumpForce;

        // ��� ������ ������ �������� ��� �����
        targetAngle = maxUpAngle;
    }

    // ---- ���������� �������� ----
    private void UpdateRotation()
    {
        // ������� ���� ������� �� ������������ ��������
        if (rb.linearVelocity.y > 0.1f)
            targetAngle = maxUpAngle;
        else if (rb.linearVelocity.y < -0.1f)
            targetAngle = maxDownAngle;
        else
            targetAngle = 0f; // ���� �������� ������ � ���� � �������������

        // ������ ������������ � �������� ����
        float newAngle = Mathf.LerpAngle(currentAngle, targetAngle, rotationSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0, 0, newAngle);
        currentAngle = newAngle;
    }

    // ---- �������� ������� ----
    private void UpdateAnimation()
    {
        if (wingSprites == null || wingSprites.Length == 0) return;

        animationTimer += Time.deltaTime;
        if (animationTimer >= frameRate)
        {
            animationTimer = 0f;
            currentFrame = (currentFrame + 1) % wingSprites.Length;
            spriteRenderer.sprite = wingSprites[currentFrame];
        }
    }

    // ---- ��������� ������������ ----
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // ���� ����������� � ������ ��� � ����� (�����) � Game Over
        if (collision.gameObject.CompareTag("Pipe") || collision.gameObject.CompareTag("Ground"))
        {
            Die();
        }
    }

    // ---- ������ ----
    private void Die()
    {
        if (isGameOver) return;
        isGameOver = true;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeAll; // полностью заморозить

        // Но если заморозить всё, она не упадёт – просто замрёт в воздухе.
        // Поэтому лучше:
        // rb.constraints = RigidbodyConstraints2D.FreezeRotation; // только вращение
        // и оставить гравитацию, но она может продолжать падать вниз, если есть коллайдер пола – упрётся.

        GameManager.Instance.GameOver();
    }

    // ---- ����� ��������� (��� ��������) ----
    public void ResetPlayer()
    {
        isGameOver = false;
        rb.linearVelocity = Vector2.zero;
        transform.rotation = Quaternion.identity;
        currentAngle = 0f;
        targetAngle = 0f;
        // ����� ������� ��������� ������
        if (wingSprites != null && wingSprites.Length > 0)
            spriteRenderer.sprite = wingSprites[0];
        currentFrame = 0;
        animationTimer = 0f;
    }
}