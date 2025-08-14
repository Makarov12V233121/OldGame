using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public class item : NetworkBehaviour
{
    public GameObject iteminarms=null;
    public Transform arms;
    public Vector3 morescale;
   

    private void Start()
    {
       
    }

    
    private void Update()
    {
        if(iteminarms != null)
        {
           
            iteminarms.transform.parent = arms;
            iteminarms.transform.localScale = morescale;
            iteminarms.transform.rotation =  Quaternion.identity;
        }
       
        if (Input.GetKeyDown(KeyCode.G))
        {
            
            Instantiate(iteminarms, arms.position,arms.rotation);
            Destroy(iteminarms);
            iteminarms = null;
        }
    }
    public void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "item")
        {
            morescale = other.gameObject.transform.localScale;
            iteminarms = other.gameObject;
        }  
    }
}
