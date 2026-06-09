using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;    


public class playerScript : MonoBehaviour
{
    public float speed = 5f;
    public int health = 0;
    public int score = 0;
    public TMP_Text scoretxt;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = new Vector2(0, -4.5f);
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if (Input.GetKey(KeyCode.W))
        {
            transform.Translate(Vector2.up * speed * Time.deltaTime);

        }
        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(Vector2.down * speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(Vector2.left * speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(Vector2.right * speed * Time.deltaTime);
        }
        transform.eulerAngles = new Vector2(0, 0);
        scoretxt.text = score.ToString();
    }
     public void OnCollisionEnter2D(Collision2D collision)
    {
       
        if (collision.gameObject.CompareTag("goal"))
        {
            transform.position = new Vector2(0, -4.5f);
            score = score + 1000;
            
        }
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
         

        if (collision.gameObject.CompareTag("pin"))
        {
            transform.position = new Vector2(0, -4.5f);
            int v = health + 1;
            health = v;
            if (health == 3)
            {
                
                Debug.Log("Game Over");
                scenechange(1);
            }
        }
    }
    void scenechange(int sceneindex)
      {
        SceneManager.LoadScene(sceneindex);
    }
}
