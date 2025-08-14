using UnityEngine;
using Mirror;
using System.Diagnostics;
using UnityEngine.UI;

public class RoomCustomize : MonoBehaviour
{
    public NetworkManager manager;
    public Text portname;

    
   private void Start()
    {
        manager = GetComponent<NetworkManager>();
        
    }

   
    private void Update()
    {
        manager.networkAddress=portname.text;
    }
}
