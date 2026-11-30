
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class FinishScreen : MonoBehaviour
{
    [SerializeField] private GameObject finishPanel;
    [SerializeField] private TMP_Text finishTimeText;
    [SerializeField] private MonoBehaviour playerController;

    private void Awake()
    {
        finishPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    // Показ окна завершения уровня
    public void ShowFinish(float time)
    {
        finishTimeText.text = "Уровень пройден!\nВремя: " +
                              time.ToString("F2") + " сек.";

        finishPanel.SetActive(true);

        if (playerController != null)
        {
            playerController.enabled = false;
        }

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Перезапуск уровня
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Возврат в главное меню
    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
