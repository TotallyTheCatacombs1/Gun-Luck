using UnityEngine;

public class enemyMovement : MonoBehaviour
{  
    private Rigidbody2D enemyRb;
    //Holds the enemy's rigidbody 

    public bool canGoRight = true;
    //Deteremines if the enemy can move right 

    public bool canGoLeft = false;
    //Determines if the enemy can move left   

    public float enemySpeed = 2f;
    //Determines how fast the enemy is going   

    private SpriteRenderer enemySprite; 
    //Holds the enemies sprite  

    public Transform turningPointLeft; 
    //Holds the transform for turning point left

    public Transform turningPointRight;
    //Holds the transform for turning point right  

    public bool isPlayerInRange = false;
    //Checks to see if the player is in the enemies sight

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyRb = GetComponent<Rigidbody2D>();
        //Get the rigidbody of the object (enemy in this case) holding this script  

        enemySprite = GetComponent<SpriteRenderer>();
        //Gets the sprite renderer of the object holding this script 

        //turningPointLeft = GameObject.FindGameObjectWithTag("Left Turn").GetComponent<Transform>();
        //Looks for and finds the left turning point and gets and holds its transform 

        //turningPointRight = GameObject.FindGameObjectWithTag("Right Turn").GetComponent<Transform>();
        //Looks for and finds the right turning point and gets and holds its transform
       
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.x >= turningPointRight.transform.position.x && isPlayerInRange == false)
        {
            canGoRight = false;

            canGoLeft = true;   

            transform.eulerAngles = new Vector3(0,180,0);

        } else if (transform.position.x <= turningPointLeft.transform.position.x && isPlayerInRange == false)
        {
            canGoRight = true;

            canGoLeft = false;  

            transform.eulerAngles = new Vector3(0,0,0);
        } 

    }

    void FixedUpdate()
    {
        if (canGoRight == true && canGoLeft == false)
        {
            enemyRb.linearVelocityX = enemySpeed;  
            //flipedSprite = true;
            
        } 

        if (canGoRight == false && canGoLeft == true)
        {
            enemyRb.linearVelocityX = (enemySpeed * -1); 
            //flipedSprite = false;
        }  

        
      

    }

    
} 
