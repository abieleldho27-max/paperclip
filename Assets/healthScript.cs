using UnityEngine;

public class healthScript : MonoBehaviour
    
{
    public GameObject player;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    

    // Update is called once per frame
    void Update()
    {
        
        playerScript playerscript = player.GetComponent<playerScript>();
        if (playerscript.health == 3)
        {
            Destroy(gameObject);
        }
        
    }
}
