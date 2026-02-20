using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public GameObject FinishPanel;

    private bool isPause = false;
    private bool isGameOver = false;

    void Update()
    {
      if((Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Space)) & !isGameOver) {
            if (isPause) ResumeGame();
            else PauseGame();
        }
        if (isGameOver && Input.GetKeyDown(KeyCode.Return)) RestartGame(); 
      
    }
    public void PauseGame()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
        isPause = true;
    }

    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        isPause = false;
    }

    public void GameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
        isGameOver = true;
    }
    public void Finish()
    {
        isGameOver = true;
        FinishPanel.SetActive(true);
        Time.timeScale = 0f;
    }
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void ExitGame()
    {
        Application.Quit();
    }
}
