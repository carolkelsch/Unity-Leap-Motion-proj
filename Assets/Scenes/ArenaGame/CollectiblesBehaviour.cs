using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectiblesBehavior : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0.0f, 1.0f, 0.0f, Space.Self);
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "Ball")
        {
            print("ball collision detected");
            Destroy(this.gameObject);
        }
    }
}
