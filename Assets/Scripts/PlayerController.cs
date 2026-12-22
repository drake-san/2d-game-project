using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    public float thrustForce = 10f;
    public float maxSpeed = 5f;
    private Rigidbody2D rb;
    private float elapsedTime = 0f;
    private float score = 0f;
    private int highScore = 0;
    public float scoreMultiplier = 10f;

    public Animator animator;
    public UIDocument uiDocument;
    private Label scoreText;
    private Label highScoreText;
    private Button restartButton;
    public GameObject explosionPrefab;
    public GameObject borders;

    private AudioSource engineAudio;

    public ObstacleGenerator obstacleGenerator;

    public InputAction moveForward;
    public InputAction lookAround;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        engineAudio = GetComponentInChildren<AudioSource>();

        scoreText = uiDocument.rootVisualElement.Q<Label>("ScoreLabel");
        highScoreText = uiDocument.rootVisualElement.Q<Label>("HighScoreLabel");
        restartButton = uiDocument.rootVisualElement.Q<Button>("RestartButton");

        highScore = GetHighScore();
        highScoreText.text = "High Score: " + highScore;

        restartButton.style.display = DisplayStyle.None;
        restartButton.clicked += ReloadScene;

        moveForward.Enable();
        lookAround.Enable();
    }

    // Update is called once per frame
    private void Update()
    {
        MovePlayer();
        UpdateScore();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(gameObject);
        obstacleGenerator.enabled = false;
        Instantiate(explosionPrefab, transform.position, transform.rotation);

        Destroy(borders);

        restartButton.style.display = DisplayStyle.Flex;

        SaveHighScore(Mathf.FloorToInt(score));
    }

    private void MovePlayer()
    {
        if (moveForward.IsPressed())
        {
            animator.SetBool("startEngine", true);

            Vector3 mousePos = Camera.main.ScreenToWorldPoint(lookAround.ReadValue<Vector2>());

            Vector2 direction = (mousePos - transform.position).normalized;

            transform.up = direction;

            rb.AddForce(direction * thrustForce);

            if (rb.linearVelocity.magnitude > maxSpeed)
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;

            engineAudio.enabled = true;
        }
        else
        {
            animator.SetBool("startEngine", false);
            engineAudio.enabled = false;
        }
    }

    private void UpdateScore()
    {
        elapsedTime += Time.deltaTime;

        score = Mathf.FloorToInt(elapsedTime * scoreMultiplier);

        scoreText.text = "Score: " + score;

        if (score >= highScore)
            highScoreText.text = "High Score: " + score;
    }

    private void SaveHighScore(int score)
    {
        if (score > highScore)
            PlayerPrefs.SetInt("highScore", score);
    }

    private int GetHighScore()
    {
        return PlayerPrefs.GetInt("highScore", 0);
    }

    private void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}