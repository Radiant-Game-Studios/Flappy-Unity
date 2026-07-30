using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Скорости")]
    public float backgroundSpeed = 0.5f;
    public float groundSpeed = 1.0f;
    public float pipeSpeed = 2.0f;

    [Header("Фон и земля")]
    public Transform[] backgrounds;
    public Transform[] grounds;

    [Header("Трубы")]
    public GameObject pipePrefab;
    public Transform pipeSpawnPoint;
    public float spawnInterval = 2.0f;
    public float minHeight = -2.0f;
    public float maxHeight = 2.0f;

    [Header("UI")]
    public Text scoreText;
    public GameObject gameOverPanel;
    public GameObject startPanel;   // Новая панель старта

    private int score = 0;
    private bool isGameOver = false;
    private bool isGameStarted = false;   // Флаг, что игра началась
    private List<Transform> activePipes = new List<Transform>();
    private float bgWidth;
    private float groundWidth;

    public bool IsGameStarted => isGameStarted;

    // Статический флаг, чтобы запомнить, что мы уже стартовали
    public static bool AutoStart = false;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        bgWidth = backgrounds[0].GetComponent<SpriteRenderer>().bounds.size.x;
        groundWidth = grounds[0].GetComponent<SpriteRenderer>().bounds.size.x;
    }

    private void Start()
    {
        // Проверяем флаг
        if (AutoStart)
        {
            // Если игра уже стартовала раньше, запускаем сразу
            StartGame();
            // Сбрасываем флаг, чтобы при следующем рестарте он не влиял
            AutoStart = false;
        }
        else
        {
            // Показываем стартовую панель
            startPanel.SetActive(true);
            gameOverPanel.SetActive(false);
            isGameStarted = false;
            isGameOver = false;
            score = 0;
            //UpdateScoreUI();
        }
    }

    private void Update()
    {
        if (isGameOver && Input.GetKeyDown(KeyCode.Space))
        {
            RestartGame();
            return;
        }
        if (!isGameStarted || isGameOver) return;

        // Движение фона и земли
        MoveBackground(backgrounds, bgWidth, backgroundSpeed);
        MoveBackground(grounds, groundWidth, groundSpeed);
        // Движение труб
        MovePipes();
    }

    private void MoveBackground(Transform[] elements, float width, float speed)
    {
        foreach (Transform element in elements)
        {
            element.position += Vector3.left * speed * Time.deltaTime;
            if (element.position.x < -width / 2)
            {
                element.position += Vector3.right * width * 2;
            }
        }
    }

    private void MovePipes()
    {
        for (int i = activePipes.Count - 1; i >= 0; i--)
        {
            Transform pipe = activePipes[i];
            pipe.position += Vector3.left * pipeSpeed * Time.deltaTime;
            if (pipe.position.x < -15f)
            {
                Destroy(pipe.gameObject);
                activePipes.RemoveAt(i);
            }
        }
    }

    // Запуск игры (вызывается по кнопке или пробелу)
    public void StartGame()
    {
        if (isGameStarted) return;
        isGameStarted = true;
        startPanel.SetActive(false);
        // Запускаем спавн труб
        StartCoroutine(SpawnPipes());
        UpdateScoreUI();
    }

    private IEnumerator SpawnPipes()
    {
        while (!isGameOver)
        {
            yield return new WaitForSeconds(spawnInterval);
            if (!isGameStarted) continue; // на случай, если игра не начата (но не должно быть)
            Vector3 spawnPos = pipeSpawnPoint.position;
            float randomY = Random.Range(minHeight, maxHeight);
            spawnPos.y += randomY;
            GameObject newPipe = Instantiate(pipePrefab, spawnPos, Quaternion.identity);
            activePipes.Add(newPipe.transform);
        }
    }

    public void AddScore()
    {
        if (isGameOver || !isGameStarted) return;
        score++;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = score.ToString();
    }

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;
        gameOverPanel.SetActive(true);
        // Остановить спавн труб (корутина завершится сама, т.к. while(!isGameOver))
        // Можно также остановить все трубы (не двигать)
    }

    public void RestartGame()
    {
        // Устанавливаем флаг, что при следующей загрузке нужно запустить игру сразу
        AutoStart = true;
        // Перезагружаем текущую сцену
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}