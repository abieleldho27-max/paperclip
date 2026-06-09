using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class spawnerScript : MonoBehaviour
{
    [SerializeField] private GameObject pinprefab;
    [SerializeField] private Vector2 spawnlocation;
    public int xindication;
    public float randomy;
    public float spawntimer;
    public int spawnrate = 10;
    public float speed = 10f;
    public float maxY = 4.2f;
    public float minY = -4.2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        spawntimer += (speed * Time.deltaTime);
        if (spawntimer >= (10f / spawnrate))
        { 
        spawntimer = 0;
        xindication = Random.Range(0, 2);
        randomy = Random.Range(minY, maxY);
        spawnlocation.y = randomy;
        if (xindication == 0)
        {
            spawnlocation.x = -11;
        }
        else if (xindication == 1)
        {
            spawnlocation.x = 11;
        }
        Instantiate(pinprefab, spawnlocation, Quaternion.identity);
            Debug.Log("spawned");
        }

    }
}
                                                                                           