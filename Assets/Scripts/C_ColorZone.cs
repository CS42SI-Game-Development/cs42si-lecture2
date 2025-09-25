using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class C_ColorZone : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject obj = collision.gameObject;
        if (obj != null)
        {
            obj.GetComponent<SpriteRenderer>().color = Color.yellow;
        }
    }

}
