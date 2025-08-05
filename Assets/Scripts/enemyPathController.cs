using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

public class enemyPathController : MonoBehaviour
{
    [SerializeField] float minDistToPlayer = 2f;
    Seeker seeker;

    [SerializeField] enemyWeaponHolder weaponHolder;

    GameObject Player;

    private float distToPlayer;
    private bool hasAggro;
    void Start()
    {
        seeker = gameObject.GetComponent<Seeker>();
        Player = GameObject.Find("Blayer");
        InvokeRepeating("tryShoot", 0f, weaponHolder.activeWeapon.firerate*2);
    }

    void Update()
    {
        distToPlayer = Vector3.Distance(Player.transform.position, transform.position);
        if(weaponHolder.activeWeapon.Ammo == 0){
            weaponHolder.activeWeapon.Reload();
        }
    }

    private void tryShoot()
    {
        if (distToPlayer <= minDistToPlayer){
            weaponHolder.onShoot();
        }
    }
}
