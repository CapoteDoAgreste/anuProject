using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class prologueInteractTrigger : MonoBehaviour
{
    public GameObject triggerController;
    private prologueTriggers PT;
    public bool enabled = false;
    public float maxDistance = 2f;
    public GameObject player;

    private void Start() 
    {
        PT = triggerController.GetComponent<prologueTriggers>();
    }

    private void Update() 
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if(Input.GetKeyDown(KeyCode.E))
        {
            if (Physics.Raycast(ray, out hit) && hit.collider.gameObject == gameObject)
                {
                    if (Vector3.Distance(transform.position, player.transform.position) <= maxDistance)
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
    }
}
