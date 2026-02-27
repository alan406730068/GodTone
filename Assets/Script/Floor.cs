using UnityEngine;

public class Floor : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] float movespeed = 2f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(0, movespeed * Time.deltaTime, 0);
        if (transform.position.y > 6) 
        {
            Destroy(gameObject);
            transform.parent.GetComponent<FloorManager>().SpawnFloor();
        }
    }
}
