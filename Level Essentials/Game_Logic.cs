using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement; 
using UnityEngine.UI;

public class Game_Logic : MonoBehaviour
{ 
    public bool isPlayerAlive = true;
    //Determines if the player is alive or not   

    public GameObject gameOverScreen;
    //Holds the game over screen  

    public GameObject bulletRightPrefab; 
    //Holds the prefab for the bullet moving right

    public GameObject bulletLeftPrefab; 
    //Holds the prefab for the bullet moving left

    public bulletMoveScript bulletRightScript;
    //Holds the script of the bullet moving right   

    public bulletLeftMove bulletLeftScript;
    //Holds the script of the bullet moving left 

    public int coinAmount = 3; 
    //Determines how many coins will be displayed on the screen

    public int currentMaxCoins = 3;
    //Determines how many coins there are in the entire game  

    public bool isBulletGold = false;
    //Checks to see if the coin counter is at a certain level and if the bullet is gold or rusty

    public Sprite emptyCoinSlot;
    //Holds the empty coin slot sprite 

    public Sprite fullCoinSlot;
    //Holds the full coin slot sprite  

    public Image[] coins;
    //An array that holds all the coin slots in the game (the ones displayed on the UI)

    private float lowestDamage = 1f;
    private float highestDamage = 5f; 

    public int enemyHitCounter;
    //Contains how many hits the enemy has taken with dealing damage to the player 

    private string currentScene;
    //Contains the current scene where the player is located 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bulletRightScript = bulletRightPrefab.GetComponent<bulletMoveScript>();
        bulletLeftScript = bulletLeftPrefab.GetComponent<bulletLeftMove>(); 

        currentScene = SceneManager.GetActiveScene().name;
        
    }

    // Update is called once per frame
    void Update()
    { 
        bulletRightScript.bulletDamage = Random.Range(lowestDamage, highestDamage).ConvertTo<int>();
        bulletLeftScript.bulletDamage = Random.Range(lowestDamage,highestDamage).ConvertTo<int>();

        if(isPlayerAlive == false) 
        {
            gameOverScreen.SetActive(true);
            //Makes and turns on the game over screen when the player dies 
        }  
        if(enemyHitCounter == 2 && lowestDamage < 3f && highestDamage < 7f )
        {
            lowestDamage = lowestDamage + 2f; 

            highestDamage = highestDamage + 2f; 
            
            coinAmount = 1; 


        } 
        else if (enemyHitCounter == 4 && lowestDamage < 5f && highestDamage < 9f)
        {
            lowestDamage = lowestDamage + 2f; 

            highestDamage = highestDamage + 2f; 

            coinAmount = 2; 

            isBulletGold = true;

        }
        else if (enemyHitCounter >= 6 && lowestDamage < 6f && highestDamage < 10f)
        {
            lowestDamage = lowestDamage + 2f; 

            highestDamage = highestDamage + 2f; 

            coinAmount = 3; 

        } 

        if(enemyHitCounter == 0)
        {
            lowestDamage = 1f;

            highestDamage = 5f; 

            coinAmount = 0; 

            isBulletGold = false;
        }
        
        for (int i = 0; i < coins.Length; i++)
        {
            if(i < currentMaxCoins)
            {
                coins[i].enabled = true;
                //"Turns on" all coins that are under the max coins
            } else
            {
                coins[i].enabled = false;
                //"Turns off" all coins that are over the max coins
            } 
            if(i < coinAmount)
            {
                coins[i].sprite = fullCoinSlot;
            } 
            else
            {
                coins[i].sprite = emptyCoinSlot;
            }

        }
    }  

    public void Restart()
    {
        SceneManager.LoadScene(currentScene);
        //Loads the 1st level when the try again button is pressed 
    }

    public void Menu()
    {
        SceneManager.LoadScene("Intro");
        //Loads the intro scene when the player presses the main menu button
    }
}
