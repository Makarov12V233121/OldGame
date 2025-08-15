using System;
using System.Collections;
using UnityEngine;

public abstract class BaseMob : MonoBehaviour
{
    public  float speed;
    public  float timeToChangeDirection;
    public Vector3 Direction = new Vector3();
    public IEnumerator ChangeDirection()
    {
        yield return new WaitForSeconds(timeToChangeDirection);
        Direction = new Vector3(UnityEngine.Random.Range(-1f, 1f), 0f, UnityEngine.Random.Range(-1f, 1f)).normalized;
        transform.rotation = Quaternion.LookRotation(Direction);
    }
}

