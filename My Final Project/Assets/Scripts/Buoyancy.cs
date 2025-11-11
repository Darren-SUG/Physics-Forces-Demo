using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Buoyancy : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI panel;
    [SerializeField] private Button addGravity;
    [SerializeField] private Button minusGravity;
    [SerializeField] private Button addDensity;
    [SerializeField] private Button minusDensity;
    [SerializeField] private Button addMass;
    [SerializeField] private Button minusMass;
    private List<Rigidbody> rigidbodiesInTrigger = new List<Rigidbody>();
    private float dg;
    private float density;
    private float buoyant;
    private float weight;
    private float g;
    public float Grav
    {
        get
        {
            return g;
        }
        set
        {
            g = value;
        }
    }

    void Start()
    {
        addGravity.onClick.AddListener(AddGravity);
        minusGravity.onClick.AddListener(MinusGravity);
        addDensity.onClick.AddListener(AddDensity);
        minusDensity.onClick.AddListener(MinusDensity);
        minusMass.onClick.AddListener(MinusMass);
        addMass.onClick.AddListener(AddMass);
        density = 1000.0f;
        g = 9.807f;
    }

    void FixedUpdate()
    {
        foreach (Rigidbody rb in rigidbodiesInTrigger)
        {
            g = Mathf.Round(g * 1000.0f) * 0.001f;
            density = Mathf.Round(density);
            dg = 0.5f * density * rb.velocity.magnitude * rb.velocity.magnitude * 1.05f;
            weight = Mathf.Round(rb.mass * g * 100.0f) * 0.01f;
            buoyant = Mathf.Round(density * g * 100.0f) * 0.01f;
            if(rb.GetComponent<Magnet>() == null)
            {
                panel.text = string.Format("Buoyancy: {0}N\nWeight: {1}N\nGravity: {2}m/s^2\nDrag: {3}N\nDensity of Water: {4}kg/m^3\nDensity of Cube: {5}kg/m^3", buoyant, weight, Mathf.Round(g * 1000.0f) * 0.001f, dg, density, Mathf.Round(rb.mass));
            }
            else 
            {
                panel.text = string.Format("Buoyancy: {0}N\nWeight: {1}N\nGravity: {2}m/s^2\nDensity of Water: {3}kg/m^3\nDensity of Cube: {4}kg/m^3", buoyant, weight, Mathf.Round(g * 1000.0f) * 0.001f, density, Mathf.Round(rb.mass));
            }
            rb.AddForce(rb.velocity.normalized * -dg);
            if (rb.mass > density)
            {
                rb.AddForce(Vector3.down * (weight - buoyant));
            }
            else if (Mathf.Abs(rb.mass - density) < 0.01f)
            {
                rb.velocity = Vector3.zero;
            }
            else if (rb.mass < density)
            {
                Transform tf = rb.transform;
                float submergedFraction = rb.mass / density;
                float cubePositionY = tf.position.y;
                float floatPoint = 20f - submergedFraction;
                if (cubePositionY - 0.5f >= floatPoint)
                {
                    tf.position = new Vector3(tf.position.x, floatPoint + 0.5f, tf.position.z);
                }
                else
                {
                    rb.AddForce(Vector3.up * (buoyant - weight));
                }
            }
        }
    }

    void OnTriggerEnter(Collider collider)
    {
        Rigidbody rb = collider.GetComponent<Rigidbody>();
        if (rb != null && !rigidbodiesInTrigger.Contains(rb))
        {
            rigidbodiesInTrigger.Add(rb);
        }
    }

    void OnTriggerExit(Collider collider)
    {
        Rigidbody rb = collider.GetComponent<Rigidbody>();
        if (rb != null && rigidbodiesInTrigger.Contains(rb))
        {
            rigidbodiesInTrigger.Remove(rb);
        }
    }

    void AddGravity()
    {
        if (g < 0)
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
        if (g > 0)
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

    void AddDensity()
    {
        density += 100;
        density = Mathf.Clamp(density, 100, 1500);
    }

    void MinusDensity()
    {
        density -= 100;
        density = Mathf.Clamp(density, 100, 1500);
    }

    void AddMass()
    {
        foreach (Rigidbody rb in rigidbodiesInTrigger)
        {
            rb.mass += 100;
            rb.mass = Mathf.Clamp(rb.mass, 100, 1500);
        }
    }

    void MinusMass()
    {
        foreach (Rigidbody rb in rigidbodiesInTrigger)
        {
            rb.mass -= 100;
            rb.mass = Mathf.Clamp(rb.mass, 100, 1500);
        }
    }
}
