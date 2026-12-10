using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject winPanel;
    public GameObject losePanel;

    private bool isGameOver = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        if (winPanel == null || losePanel == null)
        {
            Debug.Log("GameManager: winPanel or losePanel is not assigned");
            return;
        }
        winPanel.SetActive(false);
        losePanel.SetActive(false);
    }

    public void ShowWin()
    {
        if (isGameOver || winPanel == null)
            return;
        isGameOver = true;
        winPanel.SetActive(true);
    }

    public void ShowLose()
    {
        if (isGameOver || losePanel == null)
            return;
        isGameOver = true;
        losePanel.SetActive(true);
    }
}
