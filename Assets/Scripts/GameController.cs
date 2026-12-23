using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    public Image pausePlayImage;
    public Sprite pauseSprite;
    public Sprite playSprite;
    [HideInInspector] public bool pausing = false;
    [HideInInspector] public bool finished = false;

    public GameObject[] maps;
    public Image[] player1Stocks;
    public Image[] player2Stocks;
    private int[] livesLost = new int[2];

    [SerializeField] private Text player1Win;
    [SerializeField] private Text player2Win;
    [SerializeField] private Text[] restartText;
    public Image[] winBackground;
    public int maxScore;
    private float finishedAt;

    public GameObject powerUpPrefab;
    public ParticleSystem powerUpDisappear;
    public Vector3[] powerUpSpawnLocations;
    public MeshFilter Sphere;
    public MeshFilter Cube;

    void Start()
    {
        Time.timeScale = 1;
        int stage = Match.stage >= 0 && Match.stage < maps.Length ? Match.stage : Random.Range(0, maps.Length);
        Instantiate(maps[stage]);
        StartCoroutine(SpawnPowerUps());
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // The back button of a phone pauses first, and then goes to the menu
            if (Application.platform == RuntimePlatform.Android && (pausing || finished)) ExitButton();
            else ChangePlayState();
        }
        if (Input.GetKeyDown(KeyCode.R)) Restart();
    }

    public void SetStockColor(int player, Color color)
    {
        foreach (Image stock in player == 1 ? player1Stocks : player2Stocks) stock.color = color;
    }

    public void LifeLost(int player)
    {
        if (finished) return;

        Image[] stocks = player == 1 ? player1Stocks : player2Stocks;
        stocks[livesLost[player - 1]].enabled = false;
        livesLost[player - 1]++;

        if (livesLost[player - 1] >= maxScore) Finish(player == 1 ? 2 : 1);
    }

    void Finish(int winner)
    {
        finished = true;
        finishedAt = Time.unscaledTime;
        Time.timeScale = 0;
        Match.Sumocoins++;

        string text = "PLAYER " + winner + " WINS";
        if (Match.computer) text = winner == 1 ? "YOU WIN" : "COMPUTER WINS";
        player1Win.text = player2Win.text = text;

        // The upside down text at the top is for the player across the table
        player1Win.color = restartText[0].color = Color.white;
        winBackground[0].color = Color.black;
        if (!Match.computer)
        {
            player2Win.color = restartText[1].color = Color.white;
            winBackground[1].color = Color.black;
        }
    }

    public void Restart()
    {
        // A short wait, so the last swipe of the match doesn't skip the result
        if (!finished || Time.unscaledTime < finishedAt + 0.8f) return;
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ChangePlayState()
    {
        if (finished) return;
        pausing = !pausing;
        pausePlayImage.sprite = pausing ? playSprite : pauseSprite;
        Time.timeScale = pausing ? 0 : 1;
    }

    public void ExitButton()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("TitleScreen");
    }

    IEnumerator SpawnPowerUps()
    {
        while (true)
        {
            // A new power-up every 6 to 12 seconds, if there is none on the field
            yield return new WaitForSeconds(Random.Range(6f, 12f));
            if (GameObject.FindGameObjectWithTag("PowerUp") == null)
            {
                Instantiate(powerUpPrefab, powerUpSpawnLocations[Random.Range(0, powerUpSpawnLocations.Length)], Quaternion.identity);
            }
        }
    }
}
