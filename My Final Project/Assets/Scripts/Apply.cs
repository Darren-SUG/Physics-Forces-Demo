using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Apply : MonoBehaviour
{
    [SerializeField] private Button increase;
    [SerializeField] private Button decrease;
    [SerializeField] private Friction script;
    private float forceNeeded;
    private int forceApplied;
    public int ForceApplied
    {
        get
        {
            return forceApplied;
        }
        set
        {
            forceApplied = value;
        }
    }
    private float force;
    public float Force
    {
        get
        {
            return force;
        }
        set
        {
            force = value;
        }
    }
    private Rigidbody r;
    private bool isButtonHeld = false;

    void Start()
    {
        forceApplied = 50;
        increase.onClick.AddListener(IncreaseForce);
        decrease.onClick.AddListener(DecreaseForce);
    }

    void FixedUpdate()
    {
        forceNeeded = script.ForceNeeded;
        if(r != null && isButtonHeld && forceNeeded < forceApplied)
        {
            force = forceApplied;
        }
        else
        {
            force = 0f;
        }
        if(r != null)
        {
            r.AddForce(new Vector3(0, 0, force));
        }
    }

    public void OnButtonPress()
    {
        isButtonHeld = true;
    }

    public void OnButtonRelease()
    {
        isButtonHeld = false;
    }

    void OnCollisionStay(Collision collision)
    {
        r = collision.collider.GetComponent<Rigidbody>();
    }

    void IncreaseForce()
    {
        forceApplied += 5;
        forceApplied = Mathf.Clamp(forceApplied, 5, 60);
    }

    void DecreaseForce()
    {
        forceApplied -= 5;
        forceApplied = Mathf.Clamp(forceApplied, 5, 60);
    }
}
