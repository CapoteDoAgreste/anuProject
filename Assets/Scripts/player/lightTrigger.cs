using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lightTrigger : MonoBehaviour
{
    playerMove playerdata = null;
    public GameObject Player;
    string Name = "PlayerBody";
    // Start is called before the first frame update
    void Start() {
        playerdata = Player.GetComponent<playerMove>();
    }

    void OnTriggerEnter(Collider collider)
    {
        if(collider.gameObject == Player)
        {
            
            bool lightt = playerdata.onLight;

            if(lightt)
            {
                lightt = false;
            }
            else
            {
                lightt = true;
            }

            playerdata.onLight = lightt;
            Debug.Log("colisão dentro do if");
            Debug.Log(playerdata.onLight);
        }
    }

    void OnTriggerExit(Collider collider)
    {
        if (collider.gameObject.gameObject == Player)
        {
            Debug.Log("saiu da colisão dentro do if");
            bool lightt = playerdata.onLight;

            if (lightt)
            {
                lightt = false;
            }
            else
            {
                lightt = true;
            }
            Debug.Log(playerdata.onLight);
            playerdata.onLight = lightt;
        }
    }


}
