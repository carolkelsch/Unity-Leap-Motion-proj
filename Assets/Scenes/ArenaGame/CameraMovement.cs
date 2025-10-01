using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public GameObject Player = new GameObject();
    Vector3 goal;

    // Start is called before the first frame update
    void Start()
    {
        goal = new Vector3(0f,8f,-8f);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Player.transform.position + goal;

    }
}
