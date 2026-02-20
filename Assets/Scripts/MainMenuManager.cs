using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    string gameScenename = "GameScene";
    public void StartGame()
    {
        SceneManager.LoadScene(gameScenename);
    }
    public void Quit()
    {
        Application.Quit();
    }
}
