using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;


public class Scenechanger : MonoBehaviour 
{
    public void startscene(int sceneID)
    {
        SceneManager.LoadScene(sceneID);
    }
}
