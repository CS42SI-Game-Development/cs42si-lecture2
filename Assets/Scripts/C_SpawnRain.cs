using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class C_SpawnRain : MonoBehaviour
{

    public GameObject RainDropPrefab;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            GameObject rainDrop = Instantiate(RainDropPrefab);
            float randomX = Random.Range(-6, 6);
            rainDrop.GetComponent<Transform>().position = new Vector2(randomX, 5);
        }
    }

}
