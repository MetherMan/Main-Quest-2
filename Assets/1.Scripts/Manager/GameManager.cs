using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("¸ñÇ¥")]
    [SerializeField] private int targetItemCount = 5;

    public int TargetItemCount => targetItemCount;
    public int CollectedCount { get; private set; }

    [Header("UI")]
    [SerializeField] private UIManager uiManager;
    [SerializeField] private GameObject clearPanel;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        CollectedCount = 0;
        clearPanel.SetActive(false);

        uiManager.UpdateItemText(CollectedCount, targetItemCount);
    }

    public void OnItemCollected()
    {
        CollectedCount++;
        uiManager.UpdateItemText(CollectedCount, targetItemCount);

        if (CollectedCount >= targetItemCount)
        {
            GameClear();
        }
    }

    private void GameClear()
    {
        clearPanel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
