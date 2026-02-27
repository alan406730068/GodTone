using UnityEngine;

public class FloorManager : MonoBehaviour
{
    [SerializeField] GameObject[] Floorprefabs;
    public void SpawnFloor() 
    {
       int r =  Random.Range(0, Floorprefabs.Length);
       GameObject floor = Instantiate(Floorprefabs[r],transform);
        floor.transform.position = new Vector3(Random.Range(-3.8f, 3.8f), -6f, 0f);
    }
}
