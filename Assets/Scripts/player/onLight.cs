using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class onLight : MonoBehaviour
{
    public bool light = false;
    public GameObject[] lights;
    public playerMove movement;

    void Start()
    {
        movement = gameObject.GetComponent<playerMove>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "light")
        {
            Debug.Log("OnLight");
            if (movement.slowed)
            {
                movement.moveSpd = 5f;
                movement.slowed = false;
                Debug.Log("Not more slowed!");
            }
        }
    }

}
