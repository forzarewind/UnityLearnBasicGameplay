using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour  
{
    //when the fish gets to the topbound. then destroy it
    private float TopBound = 35;
    // when the animals get past the player, destroy them
    private float LowerBound = -10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //If an object goes past the player's view in the game, remove that object
        if (transform.position.z > TopBound)
        {
            Destroy(gameObject);
        }
        else if (transform.position.z < LowerBound)
        {
            Debug.Log("GAME OVER");
            Destroy(gameObject);
        }

       
    }
}
