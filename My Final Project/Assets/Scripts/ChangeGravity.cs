using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChangeGravity : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private TextMeshProUGUI panel;
    [SerializeField] private Button increaseGravity;
    [SerializeField] private Button decreaseGravity;
    [SerializeField] private Button switchDirection;
    [SerializeField] private Button switchAxis;
    private bool axis;
    private Vector3 down;
    private Vector3 left;
    private float g;
    private string direction;
    private string axes;
    private Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        increaseGravity.onClick.AddListener(AddGravity);
        decreaseGravity.onClick.AddListener(MinusGravity);
        switchDirection.onClick.AddListener(SwitchDirection);
        switchAxis.onClick.AddListener(SwitchAxis);
        down = Vector3.down;
        left = Vector3.left;
        axis = true;
        g = 9.81f;
    }

    // Update is called once per frame
    void Update()
    {
        if(g < 0)
        {
            direction = "Up/Right";
        }
        else
        {
            direction = "Down/Left";
        }
        if(axis)
        {
            axes = "Vertical";
        }
        else
        {
            axes = "Horizontal";
        }
        panel.text = string.Format("Gravity: {0}m/s^2\nDirection: {1}\nAxis: {2}\n Current Velocity: {3}m/s", Mathf.Abs(g), direction, axes, rb.velocity.magnitude);
        if(axis)
        {
            Physics.gravity = down.normalized * g;
        }
        else
        {
            Physics.gravity = left.normalized * g;
        }
    }

    void SwitchDirection()
    {
        g = -g;
    }

    void SwitchAxis()
    {
        axis = !axis;
    }

    void AddGravity()
    {
        if(g < 0)
        {
            g -= 1;
            g = Mathf.Clamp(g, -20.81f, -0.81f);
            
        }
        else
        {
            g += 1;
            g = Mathf.Clamp(g, 0.81f, 20.81f);
        }
        
    }

    void MinusGravity()
    {
        if(g > 0)
        {
            g -= 1;
            g = Mathf.Clamp(g, 0.81f, 20.81f);
        }
        else
        {
            g += 1;
            g = Mathf.Clamp(g, -20.81f, -0.81f);
        }
    }
}
