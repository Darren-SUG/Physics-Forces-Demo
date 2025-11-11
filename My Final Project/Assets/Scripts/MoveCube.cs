using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class MoveCube : MonoBehaviour
{
    [SerializeField] private SwitchCamera cam;
    private Camera mainCamera;
    private Vector3 offset;
    private float objectYPosition;
    private float objectZPosition;
    private Transform selectedObject;
    private bool isDragging = false;
    public bool IsDragging
    {
        get
        {
            return isDragging;
        }
        set
        {
            isDragging = value;
        }
    }

    void Start()
    {
        
    }

    void Update()
    {
        if (cam != null)
        {
            mainCamera = cam.MainCam;
        }
        else
        {
            mainCamera = Camera.main;
        }
        if (Input.GetMouseButtonDown(0) && !isDragging && !IsPointerOverUIElement())
        {
            RaycastHit hit;
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, ~LayerMask.GetMask("Ignore Raycast")))
            {
                if (hit.transform != null && hit.transform.GetComponent<MoveCube>())
                {
                    selectedObject = hit.transform;
                    isDragging = true;
                    objectYPosition = selectedObject.position.y;
                    objectZPosition = selectedObject.position.z;
                }
            }
        }
        if (Input.GetMouseButtonUp(0) && isDragging)
        {
            isDragging = false;
            selectedObject = null;
        }

        if (isDragging && selectedObject != null && mainCamera.transform.rotation.eulerAngles.x == 90)
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            Plane plane = new Plane(Vector3.up, new Vector3(0, objectYPosition, 0));
            float distance;
            if (plane.Raycast(ray, out distance))
            {
                Vector3 point = ray.GetPoint(distance);
                selectedObject.position = new Vector3(point.x, objectYPosition, point.z);
            }
        }
        else if (isDragging && selectedObject != null && mainCamera.transform.rotation.eulerAngles.x == 0)
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            Plane plane = new Plane(Vector3.forward, new Vector3(0, 0, objectZPosition));
            float distance;
            if (plane.Raycast(ray, out distance))
            {
                Vector3 point = ray.GetPoint(distance);
                selectedObject.position = new Vector3(point.x, point.y, objectZPosition);
            }
        }
    }

    private bool IsPointerOverUIElement()
    {
        return EventSystem.current.IsPointerOverGameObject();
    }
}
