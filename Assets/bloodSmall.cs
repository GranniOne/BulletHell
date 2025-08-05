using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bloodSmall : MonoBehaviour
{
    [SerializeField] Sprite[] splatters;

    private void Awake()
    {
        GetComponent<SpriteRenderer>().sprite = splatters[Random.Range(0,splatters.Length)];
    }

    public void destroySelf()
    {
        Destroy(gameObject);
    }
}
