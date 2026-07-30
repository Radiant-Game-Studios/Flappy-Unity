using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    // --- Синглтон ---
    public static GameManager Instance { get; private set; }

    // --- Настройки движения ---
    [Header("Скорости")]
    public float backgroundSpeed = 0.5f;   // очень медленно
    public float groundSpeed = 1.0f;       // чуть быстрее
    public float pipeSpeed = 2.0f;         // скорость движения труб

    // --- Фон и земля (по 2 объекта) ---
    [Header("Фон и земля")]
    public Transform[] backgrounds;        // два фоновых спрайта
    public Transform[] grounds;            // два спрайта земли

    // --- Трубы ---
    [Header("Трубы")]
    public GameObject pipePrefab;          // префаб трубы (содержит триггер и коллайдеры)
    public Transform pipeSpawnPoint;       // точка спавна (справа за экраном)
    public float spawnInterval = 2.0f;     // интервал между появлением труб
    public float minHeight = -2.0f;        // минимальное вертикальное смещение
    public float maxHeight = 2.0f;         // максимальное вертикальное смещение

    // --- UI и Game Over ---
    [Header("UI")]
    public Text scoreText;                 // текст для отображения счёта
    public GameObject gameOverPanel;       // панель "Game Over"

    // --- Приватные переменные ---
    private int score = 0;
    private bool isGameOver = false;
    private List<Transform> activePipes = new List<Transform>(); // список активных труб

    // Ширина фона и земли (вычисляется один раз)
    private float bgWidth;
    private float groundWidth;

    private void Awake()
    {
        // Реализация синглтона
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        // Получаем ширину спрайтов (предполагается, что у них есть SpriteRenderer)
        bgWidth = backgrounds[0].GetComponent<SpriteRenderer>().bounds.size.x;
        groundWidth = grounds[0].GetComponent<SpriteRenderer>().bounds.size.x;

        // Сброс счёта
        score = 0;
        UpdateScoreUI();
        gameOverPanel.SetActive(false);
    }

    private void Start()
    {
        // Запускаем бесконечный спавн труб
        StartCoroutine(SpawnPipes());

        // Расставляем фоны
        float bgW = backgrounds[0].GetComponent<SpriteRenderer>().bounds.size.x;
        backgrounds[0].position = new Vector3(0, backgrounds[0].position.y, 0);
        backgrounds[1].position = new Vector3(bgW, backgrounds[1].position.y, 0);

        // Расставляем земли
        float grW = grounds[0].GetComponent<SpriteRenderer>().bounds.size.x;
        grounds[0].position = new Vector3(0, grounds[0].position.y, 0);
        grounds[1].position = new Vector3(grW, grounds[1].position.y, 0);
    }

    private void Update()
    {
        if (isGameOver) return; // если игра окончена – ничего не двигаем

        // 1. Движение фона (зацикливание)
        MoveBackground(backgrounds, bgWidth, backgroundSpeed);
        // 2. Движение земли (зацикливание)
        MoveBackground(grounds, groundWidth, groundSpeed);
        // 3. Движение труб
        MovePipes();
    }

    // ---- Метод для зацикленного движения фона / земли ----
    private void MoveBackground(Transform[] elements, float width, float speed)
    {
        foreach (Transform element in elements)
        {
            // Двигаем влево
            element.position += Vector3.left * speed * Time.deltaTime;

            // Если ушёл за левый край – перебрасываем вправо
            if (element.position.x < -width)
            {
                element.position += Vector3.right * width * 2;
            }
        }
    }

    // ---- Движение труб ----
    private void MovePipes()
    {
        for (int i = activePipes.Count - 1; i >= 0; i--)
        {
            Transform pipe = activePipes[i];
            pipe.position += Vector3.left * pipeSpeed * Time.deltaTime;

            // Если труба ушла далеко за левый край – удаляем
            if (pipe.position.x < -15f) // подберите значение под вашу сцену
            {
                Destroy(pipe.gameObject);
                activePipes.RemoveAt(i);
            }
        }
    }

    // ---- Корутина спавна труб ----
    private IEnumerator SpawnPipes()
    {
        while (!isGameOver)
        {
            yield return new WaitForSeconds(spawnInterval);

            // Создаём трубу в точке спавна
            Vector3 spawnPos = pipeSpawnPoint.position;
            // Случайное смещение по Y
            float randomY = Random.Range(minHeight, maxHeight);
            spawnPos.y += randomY;

            GameObject newPipe = Instantiate(pipePrefab, spawnPos, Quaternion.identity);
            activePipes.Add(newPipe.transform);
        }
    }

    // ---- Вызывается из скрипта трубы при прохождении триггера ----
    public void AddScore()
    {
        if (isGameOver) return;
        score++;
        UpdateScoreUI();
    }

    // ---- Обновление текста счёта ----
    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = score.ToString();
    }

    // ---- Вызывается при столкновении с трубой ----
    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;
        gameOverPanel.SetActive(true);
        // При желании можно остановить время: Time.timeScale = 0;
        // Но лучше оставить, чтобы анимации продолжались.
    }

    // ---- Дополнительно: метод для перезапуска (можно вызвать по кнопке) ----
    public void RestartGame()
    {
        // Перезагрузка сцены или сброс состояния
        // Простой вариант: перезагрузить текущую сцену
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}