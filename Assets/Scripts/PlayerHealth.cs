using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] ParticleSystem ps;
    [SerializeField] weaponHolder wh;
    [SerializeField] Gamemanager gm;

    [SerializeField] GameObject bloodSplat;
    public int health;

    private bool isLow;

    private Rigidbody2D rb2D;
    private void Awake(){
        rb2D = GetComponent<Rigidbody2D>();
    }


    public void takeDMG(int dmg){  
        ps.Play();
        health -= dmg;
        dropBlood();
    }


    private void FixedUpdate(){
        if (health <= 0){
            gm.GameOver();
        }

        if(health < 5){
            dropBlood();

        }

    }

    private void dropBlood(){
        if(Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0)
        {
            Instantiate(bloodSplat, transform.position, transform.rotation);
        }
    }
}
