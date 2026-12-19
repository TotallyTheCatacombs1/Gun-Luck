using UnityEngine; 
using UnityEngine.SceneManagement;

public class introLogic : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    } 

    public void testingScene()
    {
        SceneManager.LoadScene("Testing");
        //Loads the testing scene when the button is press
    } 

    public void closeGame()
    {
        Application.Quit();
        //Closes the game when the player presses the exit button 

        Debug.Log("Player has left");
    } 

    public void selectorScene()
    {
        SceneManager.LoadScene("Selector");
        //Loads the selector scene when the player press the selector button
    }
}
