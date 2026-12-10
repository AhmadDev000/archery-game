using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Round")]
    public int totalArrows = 5;

    [Header("UI")]
    public TMP_Text scoreText;
    public TMP_Text arrowsText;
    public GameObject resultPopup;
    public TMP_Text resultText;

    int score;
    int arrowsFired;
    int arrowsResolved;

    public bool CanShoot => arrowsFired < totalArrows;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (resultPopup != null) resultPopup.SetActive(false);
        UpdateUI();
    }

    public void OnArrowFired()
    {
        arrowsFired++;
        UpdateUI();
    }

    // Called once per arrow when it has landed (or been lost)
    public void OnArrowResolved(int points)
    {
        score += points;
        arrowsResolved++;
        UpdateUI();
        Debug.Log("Hit! +" + points + "  Total score: " + score);

        if (arrowsResolved >= totalArrows) ShowResult();
    }

    void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
        if (arrowsText != null) arrowsText.text = "Arrows: " + (totalArrows - arrowsFired);
    }

    void ShowResult()
    {
        if (resultPopup != null) resultPopup.SetActive(true);
        if (resultText != null) resultText.text = "Round Over!\nScore: " + score;
    }

    public void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}