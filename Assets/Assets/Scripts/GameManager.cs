using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Score UI (TextMeshPro)")]
    public TextMeshProUGUI player1ScoreText;
    public TextMeshProUGUI player2ScoreText;

    [Header("Win Condition")]
    public int scoreToWin = 7;

    [Header("References")]
    public PuckController puck;

    [Header("Goal Sound")]
    public AudioClip goalClip;

    [Header("Game Over Panel")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI gameOverText;
    public TextMeshProUGUI restartButtonText;

    [Tooltip("Texto do botão quando o JOGADOR ganha")]
    public string winButtonLabel  = "JOGA DE NOVO E DETONA ELE!";
    [Tooltip("Texto do botão quando o JOGADOR perde")]
    public string loseButtonLabel = "SE ARREPENDA DOS SEUS PECADOS E TENTA DE NOVO!";

    [Header("Win / Lose Messages")]
    public string winMessage  = "VOCÊ GANHOU, AGORA JOGA DE NOVO!";
    public string loseMessage = "VOCÊ PERDEU PRA IA, MUITO RUIM FILHO(A) TENTA DE NOVO!";

    [Header("Win / Lose Colors")]
    public Color winPanelColor  = new Color(0f, 0.7f, 0.1f, 0.92f);
    public Color losePanelColor = new Color(0.8f, 0.05f, 0.05f, 0.92f);
    public Color winTextColor   = Color.white;
    public Color loseTextColor  = Color.white;

    private int player1Score = 0;
    private int player2Score = 0;
    private bool gameOver = false;
    private UnityEngine.UI.Image panelImage;
    private AudioSource audioSource;
    private float holdRTimer   = 0f;
    private float holdEscTimer = 0f;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        UpdateScoreUI();
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
            panelImage = gameOverPanel.GetComponent<UnityEngine.UI.Image>();
        }
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.R))
        {
            holdRTimer += Time.deltaTime;
            if (holdRTimer >= 2f) { holdRTimer = 0f; RestartGame(); }
        }
        else holdRTimer = 0f;

        if (Input.GetKey(KeyCode.Escape))
        {
            holdEscTimer += Time.deltaTime;
            if (holdEscTimer >= 3f) Application.Quit();
        }
        else holdEscTimer = 0f;
    }

    public void RegisterGoal(int playerNumber)
    {
        if (gameOver) return;

        if (playerNumber == 1) player1Score++;
        else                   player2Score++;

        if (audioSource != null && goalClip != null)
            audioSource.PlayOneShot(goalClip);

        UpdateScoreUI();
        CheckWin();

        if (!gameOver && puck != null)
            puck.ResetPuck();
    }

    void UpdateScoreUI()
    {
        if (player1ScoreText != null) player1ScoreText.text = player1Score.ToString();
        if (player2ScoreText != null) player2ScoreText.text = player2Score.ToString();
    }

    void CheckWin()
    {
        bool player1Won = player1Score >= scoreToWin;
        bool player2Won = player2Score >= scoreToWin;
        if (!player1Won && !player2Won) return;

        gameOver = true;
        if (puck != null) puck.ResetPuck();
        if (gameOverPanel != null) gameOverPanel.SetActive(true);

        if (player1Won)
        {
            if (gameOverText != null) { gameOverText.text = winMessage; gameOverText.color = winTextColor; }
            if (panelImage   != null) panelImage.color = winPanelColor;
            if (restartButtonText != null) restartButtonText.text = winButtonLabel;
        }
        else
        {
            if (gameOverText != null) { gameOverText.text = loseMessage; gameOverText.color = loseTextColor; }
            if (panelImage   != null) panelImage.color = losePanelColor;
            if (restartButtonText != null) restartButtonText.text = loseButtonLabel;
        }
    }

    public void RestartGame()
    {
        player1Score = 0;
        player2Score = 0;
        gameOver = false;
        UpdateScoreUI();
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (puck != null) puck.ResetPuck();
    }
}
