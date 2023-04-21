using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class prologueTriggers : MonoBehaviour
{
    public GameObject[] triggers;
    public bool[] triggered;
    // Start is called before the first frame update
    void Start()
    {
        triggers[0].GetComponent<prologueTriggerCollision>().enabled = true;
    }

    // Update is called once per frame
    void Update()
    {
        if(triggered[0]){
            triggers[1].GetComponent<prologueTriggerCollision>().enabled = true;
            triggers[0].GetComponent<prologueTriggerCollision>().enabled = false;
        }

        if(triggered[1]){
            triggers[2].GetComponent<prologueInteractTrigger>().enabled = true;
            triggers[1].GetComponent<prologueTriggerCollision>().enabled = false;
        }

        
    }
}
