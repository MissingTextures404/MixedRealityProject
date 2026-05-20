using UnityEngine;

public class CarRespawn : MonoBehaviour
{
    public OVRInput.RawButton RespawnButton;
    public Rigidbody Car;
    public Transform SpawnPoint;
    void Update()
    {
        if(OVRInput.GetDown(RespawnButton))
        {
            Car.transform.position = SpawnPoint.position;
        }
    }
}
