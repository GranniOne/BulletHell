using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Gamemanager : MonoBehaviour
{

    private void Start(){

    }


    private void Update(){
        if (countEnemies() == 0){
            // spiller har vundet
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex+1);

        }
    }
    private int countEnemies(){
        return GameObject.FindGameObjectsWithTag("Enemy").Length;
    }


    public void GameOver() {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
