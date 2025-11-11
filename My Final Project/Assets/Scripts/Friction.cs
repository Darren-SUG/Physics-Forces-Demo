using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Friction : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI panel;
    [SerializeField] private FrictionValues otherScript;
    [SerializeField] private Apply forceScript;
    [SerializeField] private float staticF;
    [SerializeField] private float kineticF;
    private float otherStatic;
    private float otherKinetic;
    private int forceUsed;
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
    private float force;
    private Rigidbody rb;
    private bool isMoving;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 frictionForce = -rb.velocity.normalized * (rb.mass * 9.81f * (kineticF + otherKinetic) / 2f);
        if(otherScript != null)
        {
            (otherStatic, otherKinetic) = otherScript.Frictions;
        }
        if (forceScript != null)
        {
            force = forceScript.Force;
            forceUsed = forceScript.ForceApplied;
        }
        forceNeeded = rb.mass * 9.81f * (staticF + otherStatic) / 2f;
        if (Mathf.Abs(rb.velocity.z) > 0f)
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
        if (Mathf.Abs(rb.velocity.z) < 0.022f)
        {
            rb.velocity = Vector3.zero;
        }
        panel.text = string.Format("Static Friction Average: {0}\nKinetic Friction Average: {1}\nForce Needed: {2}N\nForce Used: {3}N\nFriction Force: {4}N\nCurrent Velocity: {5}m/s", (staticF + otherStatic) / 2, (kineticF + otherKinetic) / 2, forceNeeded, forceUsed, frictionForce.magnitude, rb.velocity.magnitude);

    }
}
