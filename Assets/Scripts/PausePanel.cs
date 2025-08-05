using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PausePanel : MonoBehaviour
{
    [SerializeField] GameObject pausePanel;

    

    public void Resume()
    {
        Time.timeScale = 1;
        pausePanel.SetActive(false);
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1;
    }

    public void MainMenu(){
        SceneManager.LoadScene(0);
        Time.timeScale = 1;
    }

    public void Quit(){
        Application.Quit();
    }

    private void Update(){
        if(Input.GetKeyDown(KeyCode.Escape)){
            if (pausePanel.activeSelf){
                Resume();
            }else{
                pausePanel.SetActive(true);
                Time.timeScale = 0;
            }
            
        }
    }

    


}
