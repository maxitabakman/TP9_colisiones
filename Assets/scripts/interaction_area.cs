using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class interaction_area : MonoBehaviour
{
    public scoreUImanager scoreuimgr;

    void OnCollisionEnter(Collision col){ 
    
        if(col.gameObject.CompareTag("pickable")){ 
        Debug.Log("hubo colision con un pickable");
        Destroy(col.gameObject);
        scoreuimgr.addpointandupdatedcoreUI();
        }
    }

}
