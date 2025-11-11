using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Elastic : MonoBehaviour
{
    [SerializeField] private Button addElastic;
    [SerializeField] private Button minusElastic;
    [SerializeField] private Button addDamper;
    [SerializeField] private Button minusDamper;
    [SerializeField] private Button addMass;
    [SerializeField] private Button minusMass;
    [SerializeField] private Button decreaseDensity;
    [SerializeField] private Button increaseDensity;
    [SerializeField] private TextMeshProUGUI panel;
    [SerializeField] private Transform anchorPoint;
    [SerializeField] private float springConstant = 10.0f;
    [SerializeField] private float dampingFactor = 0.1f;
    private float dg;
    private float density;
    private Vector3 restingPosition;
    private Rigidbody rb;
    private LineRenderer lineRenderer;

    void Start()
    {
        density = 1.293f;
        addElastic.onClick.AddListener(AddElastic);
        minusElastic.onClick.AddListener(MinusElastic);
        addDamper.onClick.AddListener(AddDamper);
        minusDamper.onClick.AddListener(MinusDamper);
        if (addMass != null)
        {
            minusMass.onClick.AddListener(MinusMass);
            addMass.onClick.AddListener(AddMass);
        }
        decreaseDensity.onClick.AddListener(DecreaseDensity);
        increaseDensity.onClick.AddListener(IncreaseDensity);
        rb = GetComponent<Rigidbody>();
        restingPosition = transform.position;
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.startWidth = 0.1f;
        lineRenderer.endWidth = 0.1f;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default")); 
        lineRenderer.startColor = Color.green;
        lineRenderer.endColor = Color.green;
    }

    void FixedUpdate()
    {
        Vector3 displacement = transform.position - anchorPoint.position;
        Vector3 restoringForce = -springConstant * displacement;
        Vector3 dampingForce = -dampingFactor * rb.velocity;
        if ((dg * rb.velocity.normalized).magnitude > (restoringForce + dampingForce).magnitude)
        {
            dg = (restoringForce + dampingForce).magnitude;
        }
        else
        {
            dg = 0.5f * density * rb.velocity.magnitude * rb.velocity.magnitude * 1.05f;
        }
        rb.AddForce(restoringForce + dampingForce + (rb.velocity.normalized * -dg));
        if (lineRenderer != null && anchorPoint != null)
        {
            lineRenderer.SetPosition(0, anchorPoint.position); 
            lineRenderer.SetPosition(1, transform.position);
        }
        panel.text = string.Format("{0}\nSpring Constant: {1}\nDamping Factor: {2}\nElastic Force: {3}N\nDrag Force: {4}N\nDensity: {5}kg/m^−3\nMass: {6}kg", gameObject.name, springConstant, dampingFactor, (restoringForce + dampingForce).magnitude, dg, density, rb.mass);
    }

    void AddElastic()
    {
        springConstant += 1;
        springConstant = Mathf.Clamp(springConstant, 1, 20);
    }

    void MinusElastic()
    {
        springConstant -= 1;
        springConstant = Mathf.Clamp(springConstant, 1, 20);
    }

    void AddDamper()
    {
        dampingFactor += 0.1f;
        dampingFactor = Mathf.Clamp(dampingFactor, 0.1f, 4f);
    }

    void MinusDamper()
    {
        dampingFactor -= 0.1f;
        dampingFactor = Mathf.Clamp(dampingFactor, 0.1f, 4f);
    }

    void AddMass()
    {
        rb.mass += 1;
    }

    void MinusMass()
    {
        rb.mass -= 1;
        rb.mass = Mathf.Clamp (rb.mass, 1, Mathf.Infinity);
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
}
