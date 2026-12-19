using System;
using Unity.VisualScripting;
using UnityEngine;

public class SpikeAttack : MonoBehaviour
{ 
    public Game_Logic gameLogic;
    public Player_Hp playerHp; 
    public PolygonCollider2D spikeCollider; 
    public int spikeDamage = 1; 
    public float spikeAttackCooldown = 0f; 
    public float spikeResetCooldown = 2f;
    void Awake()
    {
        playerHp = GameObject.FindGameObjectWithTag("Player").GetComponent<Player_Hp>();
        //Looks for the player through it's tag and gets it's hp script 

        gameLogic = GameObject.FindGameObjectWithTag("Logic").GetComponent<Game_Logic>();
        //Gets the game logic script through its tag
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is create
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(spikeAttackCooldown > 0f)
        {
            spikeAttackCooldown = spikeAttackCooldown - (1*Time.deltaTime);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player") == true && spikeAttackCooldown <= 0f)
        {
            playerHp.playerHp = playerHp.playerHp - spikeDamage;

            spikeAttackCooldown = spikeResetCooldown; 

            gameLogic.enemyHitCounter = 0;
        }
    }
}
