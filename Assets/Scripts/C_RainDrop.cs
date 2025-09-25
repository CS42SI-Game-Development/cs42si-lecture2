using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class C_RainDrop : MonoBehaviour
{

    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject collidedWith = collision.gameObject;
        // Ignore other rain drops
        if (collidedWith.CompareTag("RainDrop"))
        {
            return;
        }
        Destroy(gameObject);
    }

}
