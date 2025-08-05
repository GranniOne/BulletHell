using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    [SerializeField] ParticleSystem ps;
    [SerializeField] enemyWeaponHolder weaponHolder;
    [SerializeField] GameObject bodyObject;
    public int health;
   
    void Update()
    {
        if(health <= 0){
        destroySelf();
        }
    }

    void destroySelf(){
    weaponHolder.ChangeWeapon(null);
    Instantiate(bodyObject, transform.position, transform.rotation);
    ps.Play();
    Destroy(gameObject);
}

    public void takeDMG(int dmg){
    ps.Play();
    health -= dmg;
}



}
