using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Magnet : MonoBehaviour
{
    [SerializeField] private Buoyancy water;
    [SerializeField] private TextMeshProUGUI panel;
    [SerializeField] private Button addRange;
    [SerializeField] private Button minusRange;
    [SerializeField] private Button addForce;
    [SerializeField] private Button minusForce;
    [SerializeField] private Button addMass;
    [SerializeField] private Button minusMass;
    [SerializeField] private FrictionValues otherScript;
    [SerializeField] private float magneticForce = 10f;    
    [SerializeField] private float staticF;
    [SerializeField] private float kineticF;
    [SerializeField] private float min;
    [SerializeField] private float max;
    [SerializeField] private float addMF;
    [SerializeField] private bool isNorthPole;
    public bool IsNorthPole
    {
        get
        {
            return isNorthPole;
        }
        set
        {
            isNorthPole = value;
        }
    }
    private MoveCube moveScript;
    private Rigidbody rb;
    private SphereCollider sphere;
    private float radius;
    private float otherStatic;
    private float otherKinetic;
    private bool isMoving;
    private bool touchingFloor;
    private bool touchMagnet;
    private float g;
    private float distance;
    private float forceNeeded;
    public float ForceNeeded
    {
        get
        {
            return forceNeeded;
        }
        set
        {
            forceNeeded = value;
        }
    }

    void Start()
    {
        moveScript = GetComponent<MoveCube>();
        rb = GetComponent<Rigidbody>();
        sphere = GetComponent<SphereCollider>();
        minusRange.onClick.AddListener(MinusRange);
        addRange.onClick.AddListener(AddRange);
        addForce.onClick.AddListener(AddMForce);
        minusForce.onClick.AddListener(MinusMForce);
        if(addMass != null && minusMass != null)
        {
            addMass.onClick.AddListener(AddMass);
            minusMass.onClick.AddListener(MinusMass);
        }
    }

    void FixedUpdate()
    {
        if(water != null)
        {
            g = water.Grav;
        }
        else
        {
            g = 9.81f;
        }
        forceNeeded = rb.mass * g * (staticF + otherStatic) / 2f;
        radius = sphere.radius * 2;
        transform.GetChild(0).localScale = new Vector3 (radius, radius, radius);
        if(otherScript != null)
        {
            (otherStatic, otherKinetic) = otherScript.Frictions;
        }
        if(touchingFloor)
        {
            Vector3 frictionForce = -rb.velocity.normalized * (rb.mass * g * (kineticF + otherKinetic) / 2f);
            if (rb.velocity.magnitude > 0f)
            {
                isMoving = true;
            }
            else
            {
                isMoving = false;
            }
            if (isMoving)
            {
                rb.AddForce(frictionForce);
            }
            if (rb.velocity.magnitude < 0.02f)
            {
                rb.velocity = Vector3.zero;
            }
        }
        if(touchMagnet)
        {
            rb.AddForce(-rb.velocity.normalized * magneticForce / distance);
        }
        if(otherScript != null && touchingFloor)
        {
            panel.text = string.Format("{0}\nMagnetic Force: {1}N\nMagnet Range: {2}m\nForce Needed: {3}N\nAverage Static Friction: {4}\nAverage Kinetic Friction: {5}\nMass: {6}kg", gameObject.name, magneticForce / distance, radius, forceNeeded, (staticF + otherStatic) / 2f, (kineticF + otherKinetic) / 2f, rb.mass);
        }
        else if(otherScript != null)
        {
            panel.text = string.Format("{0}\nMagnetic Force: {1}N\nMagnet Range: {2}m\nAverage Static Friction: {3}\nAverage Kinetic Friction: {4}\nMass: {5}kg", gameObject.name, magneticForce / distance, radius, (staticF + otherStatic) / 2f, (kineticF + otherKinetic) / 2f, rb.mass);
        }
        else
        {
            panel.text = string.Format("{0}\nMagnetic Force: {1}N\nMagnet Range: {2}m", gameObject.name, Mathf.Round(magneticForce / distance), radius);
        }
    }

    void OnTriggerStay(Collider other)
    {
        Magnet otherMagnet = other.GetComponent<Magnet>();
        distance = (transform.position - otherMagnet.transform.position).magnitude;
        Transform otherCube = other.GetComponent<Transform>();
        Vector3 direction = otherCube.position - transform.position;
        if (other.isTrigger && isNorthPole )
        {
            if (touchingFloor && forceNeeded < magneticForce / distance)
            {
                if (otherMagnet.IsNorthPole)
                {
                    rb.AddForce(-direction * magneticForce / distance);
                }
                else if (!otherMagnet.IsNorthPole)
                {
                    rb.AddForce(direction * magneticForce / distance);
                }
            }
            else if (!touchingFloor)
            {
                if (otherMagnet.IsNorthPole)
                {
                    rb.AddForce(-direction * magneticForce / distance);
                }
                else if (!otherMagnet.IsNorthPole)
                {
                    rb.AddForce(direction * magneticForce / distance);
                }
            }
            
        }
        else if (other.isTrigger && !isNorthPole)
        {
            if (touchingFloor && forceNeeded < magneticForce / distance)
            {
                if (otherMagnet.IsNorthPole)
                {
                    rb.AddForce(direction * magneticForce / distance);
                }
                else if (!otherMagnet.IsNorthPole)
                {
                    rb.AddForce(-direction * magneticForce / distance);
                }
            }
            else if (!touchingFloor)
            {
                if (otherMagnet.IsNorthPole)
                {
                    rb.AddForce(direction * magneticForce / distance);
                }
                else if (!otherMagnet.IsNorthPole)
                {
                    rb.AddForce(-direction * magneticForce / distance);
                }
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.GetComponent<Magnet>())
        {
            touchMagnet = true;
        }
        if(collision.gameObject.name == "Floor")
        {
            touchingFloor = true;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if(collision.gameObject.name == "Floor")
        {
            touchingFloor = false;
        }
        if(collision.gameObject.GetComponent<Magnet>())
        {
            touchMagnet = false;
        }
    }

    void AddRange()
    {
        sphere.radius += 1;
        sphere.radius = Mathf.Clamp(sphere.radius, 1, 5);
    }

    void MinusRange()
    {
        sphere.radius -= 1;
        sphere.radius = Mathf.Clamp(sphere.radius, 1, 5);
    }

    void AddMForce()
    {
        magneticForce += addMF;
        magneticForce = Mathf.Clamp(magneticForce, min, max);
    }

    void MinusMForce()
    {
        magneticForce -= addMF;
        magneticForce = Mathf.Clamp(magneticForce, min, max);
    }

    void AddMass()
    {
        rb.mass += 1;
    }

    void MinusMass()
    {
        rb.mass -= 1;
        rb.mass = Mathf.Clamp (rb.mass, 1, 20);
    }
}
