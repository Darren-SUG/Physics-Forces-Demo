using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SwitchCamera : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private Camera birdCam;
    private Button button;
    private Camera mainCam;
    public Camera MainCam
    {
        get
        {
            return mainCam;
        }
        set
        {
            mainCam = value;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        cam.enabled = true;
        birdCam.enabled = false;
        button = GetComponent<Button>();
        button.onClick.AddListener(SwitchCameras);
    }

    // Update is called once per frame
    void Update()
    {
        if(cam.enabled)
        {
            mainCam = cam;
        }
        else
        {
            mainCam = birdCam;
        }
    }
    
    void SwitchCameras()
    {
        cam.enabled = !cam.enabled;
        birdCam.enabled = !birdCam.enabled;
    }
}
