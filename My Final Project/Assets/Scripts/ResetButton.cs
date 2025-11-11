using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ResetButton : MonoBehaviour
{
    [SerializeField] private Button reset;
    // Start is called before the first frame update
    void Start()
    {
        reset.onClick.AddListener(Reset);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Reset()
    {
        CubePosition cubePosition = GetComponent<CubePosition>();
        transform.position = cubePosition.Position;
        transform.rotation = cubePosition.Rotation;
        GetComponent<Rigidbody>().Sleep();
    }
}
