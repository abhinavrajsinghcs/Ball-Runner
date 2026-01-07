using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    private Rigidbody rb;
    private bool isMovingRight = false;
    private bool hasPlayerStarted = false;

    [SerializeField] float speed = 4f;
    [HideInInspector] public bool canMove = true;

    [SerializeField] GameObject particle;
    [SerializeField] GameObject gems;

    [Header("UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;

    private int score = 0;
    private int highScore = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        highScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "High Score: " + highScore;
        scoreText.text = "Score: 0";
    }

    void Update()
    {
        if (canMove && IsInputDetected())
        {
            if (!hasPlayerStarted)
            {
                hasPlayerStarted = true;
                StartCoroutine(ShowGems(2.5f));
            }

            ChangeBoolean();
            ChangeDirection();
        }

        if (!Physics.Raycast(transform.position, Vector3.down, 2f))
        {
            FallDown();
        }
    }

    bool IsInputDetected()
    {
        if (Input.GetMouseButtonDown(0))
            return true;

        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
            return true;

        return false;
    }

    IEnumerator ShowGems(float count)
    {
        yield return new WaitForSeconds(count);
        if (canMove) gems.SetActive(true);
    }

    private void ChangeBoolean()
    {
        isMovingRight = !isMovingRight;
    }

    private void ChangeDirection()
    {
        rb.velocity = isMovingRight
            ? new Vector3(speed, 0f, 0f)
            : new Vector3(0f, 0f, speed);
    }

    private void FallDown()
    {
        canMove = false;
        rb.velocity = new Vector3(0f, -4f, 0f);

        SaveHighScore();
        StartCoroutine(ReturnToMainMenu(2.8f));
    }

    IEnumerator ReturnToMainMenu(float count)
    {
        yield return new WaitForSeconds(count);
        SceneManager.LoadScene(0);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Gem"))
        {
            Destroy(other.gameObject);

            GameObject _particle = Instantiate(
                particle,
                transform.position,
                Quaternion.identity
            );

            Destroy(_particle, 1f);

            score++;
            scoreText.text = "Score: " + score;

            if (score > highScore)
            {
                highScore = score;
                highScoreText.text = "High Score: " + highScore;
            }
        }
    }

    void SaveHighScore()
    {
        PlayerPrefs.SetInt("HighScore", highScore);
        PlayerPrefs.Save();
    }
}
