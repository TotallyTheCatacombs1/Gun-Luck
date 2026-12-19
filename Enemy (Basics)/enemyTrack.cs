using Unity.VisualScripting;
using UnityEngine;

public class enemyTrack : MonoBehaviour
{ 

    public BoxCollider2D enemyScanCollider;
    //The box collider the enemy uses to scan for the player 

    private enemyMovement enemyMoveScript;
    //Holds the movement script of the enemy 

    private Transform playersPostiton;
    //Holds the player's currnet postition 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyMoveScript = GetComponent<enemyMovement>();
        //Gets the enemy movement script and holds it inside the enemyMoveScript variable
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player") == true)
        {
            playersPostiton = collision.gameObject.transform; 
            enemyMoveScript.isPlayerInRange = true;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player") == true)
        {
            enemyMoveScript.isPlayerInRange = false;
        }
    }
}
