using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class scoreUImanager : MonoBehaviour
{
    public int score=0;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void addpointandupdatedcoreUI(){
     score ++;
     Debug.Log("puntaje: "+score);
    }
 
}
