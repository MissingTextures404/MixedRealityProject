using UnityEngine;

public class ObjectSpawning : MonoBehaviour
{
    public GameObject Spawnable;
    public GameObject Spawnable2;
    public GameObject Spawnable3;
    public GameObject Spawnable4;
    public GameObject Spawnable5;
    public Transform SpawnPoint;

    public void spawn(int i)
    {
        if (i == 0)
        {
            GameObject spawned = Instantiate(Spawnable);
            spawned.transform.position = SpawnPoint.position;
        }
        if (i == 1)
        {
            GameObject spawned = Instantiate(Spawnable2);
            spawned.transform.position = SpawnPoint.position;
        }
        if (i == 2)
        {
            GameObject spawned = Instantiate(Spawnable3);
            spawned.transform.position = SpawnPoint.position;
        }
        if (i == 3)
        {
            GameObject spawned = Instantiate(Spawnable4);
            spawned.transform.position = SpawnPoint.position;
        }
        if (i == 4)
        {
            GameObject spawned = Instantiate(Spawnable5);
            spawned.transform.position = SpawnPoint.position;
        }
    }
}
