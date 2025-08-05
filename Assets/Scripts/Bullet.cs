using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed;
    public int damage;
    public string targetTag;

    Rigidbody2D rb2d;

    // Start is called before the first frame update
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        rb2d.velocity = transform.up * speed*Random.Range(0.9f,1.1f);
        Invoke("destroySelf",3);
        
    }

    void destroySelf(){
        Destroy(gameObject);
    }


    void OnTriggerEnter2D(Collider2D col)
    {   

        // Gør skade på fjende
        if (targetTag == "Enemy" && col.gameObject.tag == "Enemy"){
            col.gameObject.GetComponent<EnemyBehavior>().takeDMG(damage);
            Destroy(gameObject);
        
        }
        if (targetTag == "Player" && col.gameObject.tag == "Player"){
            col.gameObject.GetComponent<PlayerHealth>().takeDMG(damage);
            Destroy(gameObject);
        }

        if(col.gameObject.layer == 7){
            Destroy(gameObject);
        }
        
    }

}
