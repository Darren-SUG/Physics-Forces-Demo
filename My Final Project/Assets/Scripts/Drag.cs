using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Drag : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI panel;
    [SerializeField] private Button decreaseDensity;
    [SerializeField] private Button increaseDensity;
    [SerializeField] private Button addMass;
    [SerializeField] private Button minusMass;
    private float dg;
    public float Dg
    {
        get
        {
            return dg;
        }
        set
        {
            dg = value;
        }
    }
    private float density;
    private float terminalVelocity;
    private Rigidbody rb;
    // Start is called before the first frame update
    void Start()
    {
        density = 1.293f;
        decreaseDensity.onClick.AddListener(DecreaseDensity);
        increaseDensity.onClick.AddListener(IncreaseDensity);
        minusMass.onClick.AddListener(MinusMass);
        addMass.onClick.AddListener(AddMass);
    }

    // Update is called once per frame
    void Update()
    {
        rb.mass = Mathf.Round(rb.mass);
        terminalVelocity = Mathf.Sqrt((2f * rb.mass * 9.81f)/(density * 1.05f));
        if(rb.velocity.magnitude >= terminalVelocity)
        {
            rb.velocity = rb.velocity.normalized * terminalVelocity;
        }
        if(dg > rb.mass * 9.81f)
        {
            dg = rb.mass * 9.81f;
        }
        else
        {
            dg = 0.5f * density * rb.velocity.magnitude * rb.velocity.magnitude * 1.05f;
        }
        panel.text = string.Format("Terminal Velocity: {0}m/s\nCurrent Velocity: {1}m/s\nWeight: {2}N\nDrag Force: {3}N\nDensity of Air: {4}kg/m^−3\nMass: {5}kg", terminalVelocity,rb.velocity.magnitude, Mathf.Round(rb.mass * 9.81f * 100.0f) * 0.01f, Mathf.Round(dg * 100.0f) * 0.01f, density, rb.mass);
    }

    void OnTriggerStay(Collider collider)
    {
        if(collider.GetComponent<Rigidbody>().drag == 0)
        {
            rb = collider.GetComponent<Rigidbody>();
            rb.AddForce(0, dg, 0);
        }
    }

    void OnTriggerEnter(Collider collider)
    {
        if(collider.GetComponent<Rigidbody>() == rb)
        {
            dg = 0;
        }
    }

    void IncreaseDensity()
    {
        density += 1;
    }

    void DecreaseDensity()
    {
        density -= 1;
        density = Mathf.Clamp(density, 0.293f, Mathf.Infinity);
        dg = 0;
    }

    void AddMass()
    {
        rb.mass += 5;
    }

    void MinusMass()
    {
        rb.mass -= 5;
        rb.mass = Mathf.Clamp (rb.mass, 5, Mathf.Infinity);
    }
}
