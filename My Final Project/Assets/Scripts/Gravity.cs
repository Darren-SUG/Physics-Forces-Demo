using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Gravity : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI panel;
    [SerializeField] private Button switchDirection;
    [SerializeField] private Button switchAxis;
    [SerializeField] private Button addGravity;
    [SerializeField] private Button minusGravity;
    private bool axis;
    private float gravity;
    private Vector3 horizontal;
    private Vector3 veritcal;
    private string direction;
    private string axes;
    private Rigidbody rb;
    // Start is called before the first frame update
    void Start()
    {
        switchDirection.onClick.AddListener(SwitchDirection);
        switchAxis.onClick.AddListener(SwitchAxis);
        minusGravity.onClick.AddListener(MinusGravity);
        addGravity.onClick.AddListener(AddGravity);
        gravity = -9.80665f;
        axis = true;
    }

    // Update is called once per frame
    void Update()
    {
        if(gravity > 0)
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
        horizontal = new Vector3(gravity, 0, 0);
        veritcal = new Vector3(0, gravity, 0);
        if(rb.GetComponent<Elastic>() == null)
        {
            panel.text = string.Format("Gravity: {0}m/s^2\nDirection: {1}\nAxis: {2}\nCurrent Velocity: {3}m/s", Mathf.Abs(gravity), direction, axes, rb.velocity.magnitude);
        }
        else
        {
            panel.text = string.Format("Gravity: {0}m/s^2\nDirection: {1}\nAxis: {2}", Mathf.Abs(gravity), direction, axes);
        }
    }

    void OnTriggerStay(Collider collider)
    {
        Rigidbody other = collider.GetComponent<Rigidbody>();
        if(!other.useGravity)
        {
            rb = other;
            if(axis)
            {
                other.AddForce(veritcal, ForceMode.Acceleration);
            }
            else
            {
                other.AddForce(horizontal, ForceMode.Acceleration);
            }
        }
    }

    void SwitchDirection()
    {
        gravity = -gravity;
    }

    void SwitchAxis()
    {
        axis = !axis;
    }

    void AddGravity()
    {
        if(gravity < 0)
        {
            gravity -= 1;
            gravity = Mathf.Clamp(gravity, -20.80665f, -0.80665f);
        }
        else
        {
            gravity += 1;
            gravity = Mathf.Clamp(gravity, 0.80665f, 20.80665f);
        }
        
    }

    void MinusGravity()
    {
        if(gravity > 0)
        {
            gravity -= 1;
            gravity = Mathf.Clamp(gravity, 0.80665f, 20.80665f);
        }
        else
        {
            gravity += 1;
            gravity = Mathf.Clamp(gravity, -20.80665f, -0.80665f);
        }
    }
}
