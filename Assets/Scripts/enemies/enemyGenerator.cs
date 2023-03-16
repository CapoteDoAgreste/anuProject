using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class enemyGenerator : MonoBehaviour
{
    public GameObject Enemy;
    public int genDelay = 10000;
    playerMove playerdata = null;
    public GameObject Player;
    public int enemyNumber = 0;

    int x = 4;
    int y = 0;
    int z = 4;



    // Start is called before the first frame update
    void Start()
    {
        playerdata = Player.GetComponent<playerMove>();
    }

    // Update is called once per frame
    void Update()
    {
        while (enemyNumber < 9)
        {
            var gen = Task.Run(async delegate 
            {
                await Task.Delay(genDelay);
                if (playerdata.onLight)
                {
                    Instantiate(Enemy, new Vector3(x, y, z), Quaternion.identity);
                    enemyNumber++;
                    x++;
                    z++;
                }
            });
            
        }
        
    }
}
