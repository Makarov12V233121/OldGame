using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public class Doors : NetworkBehaviour
{
    [SerializeField] private GameObject Player;
    [SerializeField] private Transform tpPos;
    public bool IsInCollider=false;
   

    
    private void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
    }
    private void Update()
    {
        if (IsInCollider == true)
        {
            StartCoroutine(doorTimer(3f));
        }
    }
    public IEnumerator doorTimer(float time)
    {
        if (Input.GetButton("Fire1")&&IsInCollider==true)
        {
            yield return new WaitForSeconds(time);
            Player.transform.position = tpPos.position;

        }
    }
    public void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            IsInCollider = true;
        }
    }
    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            IsInCollider = false;
        }
    }
}
