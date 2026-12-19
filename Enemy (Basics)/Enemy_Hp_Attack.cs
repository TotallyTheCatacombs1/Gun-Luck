using UnityEngine;

public class Enemy_Hp_Attack : MonoBehaviour
{ 
    public Player_Hp player_HP;
    //Holds the players hp  

    public Collider2D enemyCollider;
    //Holds the enemies box collider  

    public Enemy_Hp enemyHealth;
    //Holds the enemy's hp script 


    public int enemyAttackDamage = 1;
    //Determines how much damage the enemy does to the player  
 
    public float attackCooldown = 5f;
    //Determines the time between the enemies attacks  

    void Awake()
    {
        player_HP = GameObject.FindGameObjectWithTag("Player").GetComponent<Player_Hp>();
        //Gets the players hp script and saves it to playerHP
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyHealth = GetComponent<Enemy_Hp>();
    }

    // Update is called once per frame
    void Update()
    {
        if(attackCooldown > 0f)
        {
            attackCooldown = attackCooldown - (1*Time.deltaTime); 
            //Reduces the cooldown until its at zero 
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player") == true && attackCooldown <= 0f )
        {
            player_HP.playerHp = player_HP.playerHp - enemyAttackDamage;
            //Deals damage to the player when its touching the enemy while the cooldown is gone 

            enemyHealth.gameLogic.enemyHitCounter = 0;

            attackCooldown = 5f;
            //Resets the cooldown back to its original  

        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Bullet") == true)
        { 
            enemyHealth.gameLogic.enemyHitCounter = enemyHealth.gameLogic.enemyHitCounter + 1;

            enemyHealth.isEnemyHitbyBullet = true; 
        }
    }
}
