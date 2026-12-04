using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject WinTxt;
    public GameObject LoseTxt;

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
        if (WinTxt == null || LoseTxt == null)
        {
            Debug.Log("GameManager: WinTxt or LoseTxt is not assigned");
            return;
        }
        WinTxt.SetActive(false);
        LoseTxt.SetActive(false);
    }

    public void ShowWin()
    {
        if (isGameOver || WinTxt == null)
            return;
        isGameOver = true;
        WinTxt.SetActive(true);
    }

    public void ShowLose()
    {
        if (isGameOver || LoseTxt == null)
            return;
        isGameOver = true;
        LoseTxt.SetActive(true);
    }
}
