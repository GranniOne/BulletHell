using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class thrownWeapon : MonoBehaviour
{
    public Weapon weapon; 
    public GameObject droppedWeaponPrefab;
    SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        Invoke("dropWeapon",1.5f);
    }



    public void updateSprite()
    {
        spriteRenderer.sprite = weapon.sideSprite;
    }

    public void dropWeapon(){
        GameObject droppedWeaponObject = Instantiate(droppedWeaponPrefab, transform.position, transform.rotation);
        DroppedWeapon DroppedWeaponScript = droppedWeaponObject.GetComponent<DroppedWeapon>();
        DroppedWeaponScript.weapon = weapon;
        DroppedWeaponScript.updateSprite();
        Destroy(gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision){
        if (collision.gameObject.tag == "Enemy"){
            collision.gameObject.GetComponent<EnemyBehavior>().takeDMG(3);
            dropWeapon();
        }

        if (collision.gameObject.tag == "Player"){
            dropWeapon();
        }
        
    }



}
