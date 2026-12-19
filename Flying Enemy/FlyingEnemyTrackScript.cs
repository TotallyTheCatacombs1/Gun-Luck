using Unity.VisualScripting;
using UnityEngine;

public class FlyingEnemyTrackScript : MonoBehaviour
{
    public BoxCollider2D flyingEnemyScanCollider;
    //This holds the box collider that checks to see if the player is close to the flying enemy
    public bool isPlayerInRange = false;
    //Determines whether or not the player is close to flying enemy  
    public Transform playerPosition;
    //Gets and saves the position of the player
    public Rigidbody2D flyingEnemyRB;
    //Holds the flying enemies rigidbody
  


    void Awake()
    {
        playerPosition = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        //Gets the players position when the flying enemy becomes active
    }




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player") == true)
        {
            isPlayerInRange = true; 
            flyingEnemyRB.bodyType = RigidbodyType2D.Dynamic; 
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player") == true)
        {
            isPlayerInRange = false;  
            flyingEnemyRB.bodyType = RigidbodyType2D.Kinematic;
            flyingEnemyRB.linearVelocityY = 0f;

        }
    }


}
