using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public class Placer : NetworkBehaviour
{
    public Chunk newSpawnChunk;
    public GameObject[] obj1;
    public Chunk oldChunk ;


    void Start()
    {
    
    }


    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            SpawnChunk();
        }
    }
    public void SpawnChunk()
    {
        oldChunk = obj1[Random.Range(0, obj1.Length)].gameObject.GetComponent<Chunk>();
        newSpawnChunk = Instantiate(oldChunk,new Vector3(0,0,0),oldChunk.Begin.transform.rotation);
        newSpawnChunk.transform.position = oldChunk.End.position - newSpawnChunk.Begin.localPosition ;
    }
}
