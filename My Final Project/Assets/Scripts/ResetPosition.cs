using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetPosition : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerExit(Collider other)
    {
        CubePosition cubePosition = other.GetComponent<CubePosition>();
        other.transform.position = cubePosition.Position;
        other.transform.rotation = cubePosition.Rotation;
        other.GetComponent<Rigidbody>().Sleep();
    }
}
