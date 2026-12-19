using UnityEngine;

public class FlyingEnemyScript : MonoBehaviour
{ 
    public Transform turningPointRight;
    public Transform turningPointLeft; 
    public bool canFlyingRight = false;
    public bool canFlyingLeft = true; 
    public float flyingEnemySpeed = 2f; 
    public Rigidbody2D flyingEnemyRb; 
    public FlyingEnemyTrackScript flyingEnemyTrack;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(gameObject.transform.position.x <= turningPointLeft.position.x && flyingEnemyTrack.isPlayerInRange == false)
        {
            canFlyingLeft = false;
            canFlyingRight = true; 

            transform.eulerAngles = new Vector3(0,180,0);
        }
        else if(gameObject.transform.position.x >= turningPointRight.position.x && flyingEnemyTrack.isPlayerInRange == false)
        {
            canFlyingLeft = true;
            canFlyingRight = false;

            transform.eulerAngles = new Vector3(0,0,0);
        }
        
        if(flyingEnemyTrack.isPlayerInRange == true)
        {
            flyingEnemySpeed = 30f;
        } 

        else if(flyingEnemyTrack.isPlayerInRange == false)
        {
            flyingEnemySpeed = 2f;
        }

    }

    void FixedUpdate()
    {
        if(canFlyingLeft == true && canFlyingRight == false)
        {
            flyingEnemyRb.linearVelocityX = (flyingEnemySpeed * -1f);
    
        } 
        else if(canFlyingLeft == false && canFlyingRight == true)
        {
            flyingEnemyRb.linearVelocityX = flyingEnemySpeed;
            
        } 
        

    }
}
