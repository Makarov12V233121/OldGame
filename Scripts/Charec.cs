using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public class Charec : NetworkBehaviour
{
    private float speed=20;
    public Rigidbody rb;
    public Animator anim;

  
    private void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
       
    }


    private void Update()
    {
        Move();
    }

    





    public void Move()
    {
       
        
        transform.Translate(new Vector3(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"), 0) * speed * Time.deltaTime);
        if (rb.linearVelocity.x != 0 || rb.linearVelocity.z != 0)
        {
            anim.SetBool("Walk", true);
        }
        else
        {
            anim.SetBool("Walk",false);
        }
        
    }
}
