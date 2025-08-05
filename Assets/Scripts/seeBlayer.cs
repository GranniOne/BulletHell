using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using Unity.VisualScripting;
using UnityEngine;

public class seeBlayer : MonoBehaviour
{
    int layerMaskCombined = (1 << 7) | (1 << 9);
    Transform player;

    public Transform[] patrolePosition;

    private Transform[] CurrentPosition;

    public int delay = 0;
    int index = 0;
    
    IAstarAI agent;

    float switchTime = float.PositiveInfinity;
    
    float firstAggroTime = -1f;
    public float aggroTime = 0.5f;

    AIDestinationSetter AD;

    // shooting at player:
    bool playerAggro = false;
    [SerializeField]
    enemyWeaponHolder weaponHolder;


    void Start()
    {
        player = GameObject.Find("Blayer").transform;
        AD = GetComponent<AIDestinationSetter>();
        agent = GetComponent<IAstarAI>();
        CurrentPosition = patrolePosition;
        

    }
    
    void Update(){
    if((player.transform.position - gameObject.transform.position).magnitude < 20f)
    {
        Vector2 mouseDirection = player.position - gameObject.transform.position;
        Ray2D ray = new Ray2D(gameObject.transform.position, mouseDirection.normalized);
        RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction, 20f, layerMaskCombined);
        Debug.DrawRay(ray.origin, ray.direction * 20f, Color.red);
        if(hit.collider != null && hit.collider.CompareTag("Player"))
        {
            Debug.Log("Player seen");
            // spilleren er set
            if (playerAggro == false){
                firstAggroTime = Time.time;
            }
            playerAggro = true;
            AD.target = player;
            CurrentPosition = null;
            Debug.DrawLine(ray.origin, hit.point);
        }
        else
        {
            playerAggro = false;
            AD.target = null;
            CurrentPosition = patrolePosition;
            Patrole();
        }
    }
    else

    {
        Patrole();
    }

    if(playerAggro && firstAggroTime + aggroTime < Time.time){
        weaponHolder.onShoot();
    }
    
    
    }

    void Patrole()
    {   
        if (CurrentPosition.Length == 0)
        {
            return;
        } 

        bool search = false;

        

        if (agent.reachedEndOfPath && !agent.pathPending && float.IsPositiveInfinity(switchTime))
        {
            switchTime = Time.time + delay;
        }

        if (Time.time >= switchTime)
        {
            index = index + 1;
            search = true;
            switchTime = float.PositiveInfinity;
        }

        index = index % CurrentPosition.Length;
        agent.destination = CurrentPosition[index].position;

        if (search) agent.SearchPath();
    }



}