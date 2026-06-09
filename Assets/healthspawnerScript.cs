using UnityEngine;

public class healthspawnerScript : MonoBehaviour
{
    public GameObject health;
    public GameObject health2;
    public GameObject health3;
    public Vector2 healthpos;
    public Vector2 healthpos2;
    public Vector2 healthpos3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        healthpos = new Vector2(-10.5f, 5.3f);
        healthpos2 = new Vector2(-9.5f, 5.3f);
        healthpos3 = new Vector2(-8.5f, 5.3f);
        Instantiate(health, new Vector2(healthpos.x, healthpos.y), Quaternion.identity);
        Instantiate(health2, new Vector2(healthpos2.x, healthpos2.y), Quaternion.identity);
        Instantiate(health3, new Vector2(healthpos3.x, healthpos3.y), Quaternion.identity);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
