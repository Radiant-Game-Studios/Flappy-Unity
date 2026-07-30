using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; }

    [Header("Движение")]
    public float jumpForce = 5f;
    public float gravity = -9.8f;

    [Header("Вращение")]
    public float maxUpAngle = 30f;
    public float maxDownAngle = -90f;
    public float rotationSpeed = 5f;

    [Header("Анимация")]
    public Sprite[] wingSprites;
    public float frameRate = 0.1f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private float currentAngle = 0f;
    private float targetAngle = 0f;
    private float animationTimer = 0f;
    private int currentFrame = 0;
    private bool isGameOver = false;

    public Button jumpButton; // не забудьте using UnityEngine.UI;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        rb.linearVelocity = Vector2.zero;
        // Начальная позиция и вращение
        transform.rotation = Quaternion.identity;
        currentAngle = 0f;
        targetAngle = 0f;
        if (jumpButton != null)
            jumpButton.onClick.AddListener(Jump);
    }

    private void Update()
    {
        // Проверка на Game Over
        if (isGameOver) return;

        // Обработка прыжка по пробелу
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Если игра ещё не начата, то стартуем её и прыгаем
            if (!GameManager.Instance.IsGameStarted)
            {
                GameManager.Instance.StartGame();
                Jump(); // сразу прыжок
            }
            else
            {
                Jump();
            }
        }

        // Анимация крыльев (работает всегда, даже до старта)
        UpdateAnimation();
    }

    private void FixedUpdate()
    {
        // Если игра не начата или Game Over - не применяем гравитацию
        if (!GameManager.Instance.IsGameStarted || isGameOver)
            return;

        // Гравитация
        rb.linearVelocity += Vector2.up * gravity * Time.fixedDeltaTime;
        if (rb.linearVelocity.y < -15f)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -15f);

        // Обновляем вращение (плавно)
        UpdateRotation();
    }

    public void Jump()
    {
        Debug.Log("Jump() вызван!");
        if (isGameOver) return;
        // Если игра не начата, но метод вызван (например, по кнопке) - стартуем и прыгаем
        if (!GameManager.Instance.IsGameStarted)
        {
            GameManager.Instance.StartGame();
        }
        // Сбрасываем вертикальную скорость и прыгаем
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.linearVelocity += Vector2.up * jumpForce;
        targetAngle = maxUpAngle;
    }

    private void UpdateRotation()
    {
        if (rb.linearVelocity.y > 0.1f)
            targetAngle = maxUpAngle;
        else if (rb.linearVelocity.y < -0.1f)
            targetAngle = maxDownAngle;
        else
            targetAngle = 0f;

        float newAngle = Mathf.LerpAngle(currentAngle, targetAngle, rotationSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0, 0, newAngle);
        currentAngle = newAngle;
    }

    private void UpdateAnimation()
    {
        // Если игра не начата или Game Over - не проигрываем анимацию
        if (!GameManager.Instance.IsGameStarted || isGameOver)
            return;

        if (wingSprites == null || wingSprites.Length == 0) return;
        animationTimer += Time.deltaTime;
        if (animationTimer >= frameRate)
        {
            animationTimer = 0f;
            currentFrame = (currentFrame + 1) % wingSprites.Length;
            spriteRenderer.sprite = wingSprites[currentFrame];
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isGameOver) return;
        if (collision.gameObject.CompareTag("Pipe") || collision.gameObject.CompareTag("Ground"))
        {
            Die();
        }
    }

    private void Die()
    {
        if (isGameOver) return;
        isGameOver = true;
        rb.constraints = RigidbodyConstraints2D.FreezeAll;
        // Можно также остановить движение, чтобы не улетала
        // rb.velocity = Vector2.zero; // но если оставить гравитацию, она упадёт
        GameManager.Instance.GameOver();
    }

    // Метод для сброса состояния (если понадобится перезапуск без перезагрузки сцены)
    public void ResetPlayer()
    {
        isGameOver = false;
        rb.linearVelocity = Vector2.zero;
        transform.rotation = Quaternion.identity;
        currentAngle = 0f;
        targetAngle = 0f;
        if (wingSprites != null && wingSprites.Length > 0)
            spriteRenderer.sprite = wingSprites[0];
        currentFrame = 0;
        animationTimer = 0f;
        rb.constraints = RigidbodyConstraints2D.None;
    }
}