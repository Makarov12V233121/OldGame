using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public class react : NetworkBehaviour
{
    public double reactenergy = 2;
    public iteminarms itemin;
    void Start()
    {
        
    }

    
    void Update()
    {
        
    }
    public void OnTriggerEnter(Collider other)
    {
        itemin = other.gameObject.GetComponent<iteminarms>();
        reactenergy += itemin.energy;
        itemin.energy = 0;
        Destroy(other.gameObject);
    }
}
