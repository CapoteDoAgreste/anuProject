using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class prologueTriggerCollision : MonoBehaviour
{
    public GameObject triggerController;
    private prologueTriggers PT;
    public bool enabled = false;

    private void Start() {
        PT = triggerController.GetComponent<prologueTriggers>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            for (int i = 0; i < PT.triggers.Length; i++)
            {
                if (gameObject == PT.triggers[i] && enabled)
                {
                    PT.triggered[i] = true;
                }
            }
        }
    }
}
