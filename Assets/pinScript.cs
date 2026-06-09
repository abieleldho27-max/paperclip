using Unity.Jobs;
using UnityEditor.Rendering.Analytics;
using UnityEngine;

public class pinScript : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] Sprite[] sprites;
    private Sprite setcolor;
   

    private int selfindicator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        setcolor = sprites[Random.Range(0, sprites.Length)];
        GetComponent<SpriteRenderer>().sprite = setcolor;
        GameObject spawner = GameObject.FindWithTag("spawner");
        spawnerScript spawnerscript = spawner.GetComponent<spawnerScript>();
        selfindicator = spawnerscript.xindication;
       Destroy(gameObject, 6f);
        speed = Random.Range(3f, 7f);
    }

    // Update is called once per frame
    void Update()
    {
        
        if (selfindicator == 0) 
          {
           transform.Translate(Vector2.left * speed * Time.deltaTime);
            transform.eulerAngles = new Vector2(0, 180);

          }
        else if (selfindicator == 1) 
          {
                transform.Translate(Vector2.left * speed * Time.deltaTime);
              
          }
  

    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
    
}
   