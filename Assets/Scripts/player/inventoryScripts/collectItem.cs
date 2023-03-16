using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class collectItem : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject[] items;
    public float maxDistance = 2f;
    GameObject Player;
    public playerInventory inventory;

    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            foreach (GameObject item in items)
            {
                if (Physics.Raycast(ray, out hit) && hit.collider.gameObject == item)
                {
                    if (Vector3.Distance(transform.position, item.transform.position) <= maxDistance)
                    {
                        switch (item.name)
                        {
                            case "key":
                                inventory.key = true;
                                Destroy(item);
                                break;
                        }

                    }
                }
            }
        }
    }

    void Start()
    {
        items = GameObject.FindGameObjectsWithTag("Item");
        Player = GameObject.FindGameObjectWithTag("Player");
        inventory = Player.GetComponent<playerInventory>();
    }
}
