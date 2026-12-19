using UnityEngine;
using UnityEngine.SceneManagement;

public class sceneChanger : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    } 

    private void OnTriggerEnter2D(Collider2D other) 
    { 
        if(gameObject.tag == "Level 1")
        {
            SceneManager.LoadScene("Selector");
            //Loads the selector when the player enter the tigger
        }
        
        else if (gameObject.tag == "Level 2")
        {
            SceneManager.LoadScene("Thank You");
            //Loads the selector when the player enter the tigger
        }
        
    }
}
