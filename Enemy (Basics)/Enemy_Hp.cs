using Unity.VisualScripting;
using UnityEngine;

public class Enemy_Hp : MonoBehaviour
{ 
    public int enemyHP = 3; 
    //Sets the enemy hp to 3   

    public Game_Logic gameLogic;
    //Holds the game logic (for damage and game over)

    public bool isEnemyHitbyBullet = false;
    //Check to see if the enemy was hit by a bullet;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameLogic = GameObject.FindGameObjectWithTag("Logic").GetComponent<Game_Logic>();
    }

    // Update is called once per frame
    void Update()
    { 
        if(isEnemyHitbyBullet == true)
        {
            enemyHP = enemyHP - gameLogic.bulletRightScript.bulletDamage;  
            isEnemyHitbyBullet = false;
        } 

        if(enemyHP <= 0)
        { 
            gameLogic.enemyHitCounter = gameLogic.enemyHitCounter + 1; 
            

            Destroy(gameObject);
            //Destorys the enemy when its hp is at zeros
        }
    }
}
