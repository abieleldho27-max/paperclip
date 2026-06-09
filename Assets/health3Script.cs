using UnityEngine;

public class health3Script : MonoBehaviour
{
    public GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    

    // Update is called once per frame
    void Update()
    {
        
        playerScript playerscript = player.GetComponent<playerScript>();
        if (playerscript.health == 1)
        {
            Destroy(gameObject);
        }   
        
    }
}
