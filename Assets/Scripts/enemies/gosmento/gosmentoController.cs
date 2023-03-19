using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class gosmentoController : MonoBehaviour
{

    public GameObject target;
    public GameObject Player;
    public NavMeshAgent agent;
    public int State = 2;
    public int backupState = 0;
    public bool direction = true;
    private playerMove movement;

    /*
     Os estados do state são os seguintes:
        0 -- Seguir o Jogador
        1 ~ 4 -- Trilhos de movimentação
        direction = direção em que o inimigo se move
        true = em direção às salas
        false = em direção aos banheiros
     */

    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
        movement = Player.GetComponent<playerMove>();
        ChangeTargetType();
    }

    // Update is called once per frame
    void Update()
    {
        ChangeTargetType();

        agent.SetDestination(target.transform.position);

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            ChangeState();
        }

        float distance = Vector3.Distance(transform.position, Player.transform.position);

        if (distance < 5f && backupState == 0)
        {
            backupState = State;
        }

        if (distance < 5f)
        {
            State = 0;
        }
        else if(State == 0)
        {
            State = backupState;
        }

    }



    void ChangeTargetType()
    {
        if (State == 0)
        {
            target = GameObject.FindGameObjectWithTag("Player");
        }
        else
        {
            switch (State)
            {
                case 1:
                    target = GameObject.Find("rail01");
                    break;

                case 2:
                    target = GameObject.Find("rail02");
                    break;

                case 3:
                    target = GameObject.Find("rail03");
                    break;

                case 4:
                    target = GameObject.Find("rail04");
                    break;
            }
        }
    }

    void ChangeState()
    {
        if (direction)
        {
            switch (State)
            {
                case 1:
                    State += 1;
                    break;

                case 2:
                    State += 1;
                    break;

                case 3:
                    State += 1;
                    break;

                case 4:
                    direction = false;
                    break;
            }
        }
        else
        {
            switch (State)
            {
                case 4:
                    State -= 1;
                    break;

                case 3:
                    State -= 1;
                    break;

                case 2:
                    State -= 1;
                    break;

                case 1:
                    direction = true;
                    break;
            }
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Player")
        {
            movement.moveSpd = 4f;
            movement.slowed = true;
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "light")
        {
            Destroy(gameObject);
        }
    }
}