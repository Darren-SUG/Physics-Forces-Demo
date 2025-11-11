using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChangeFriction : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private TextMeshProUGUI panel;
    [SerializeField] private Button increase;
    [SerializeField] private Button decrease;
    private Apply2 forceScript;
    private int forceUsed;
    private Collider c;
    private PhysicMaterial p;
    // Start is called before the first frame update
    void Start()
    {
        c = GetComponent<Collider>();
        p = c.material;
        decrease.onClick.AddListener(DecreaseFriction);
        increase.onClick.AddListener(IncreaseFriction);
        forceScript = GetComponent<Apply2>();
    }

    // Update is called once per frame
    void Update()
    {
        forceUsed = forceScript.ForceApplied;
        panel.text = string.Format("Static Friction Average: {0}\nKinetic Friction Average: {1}\n Force Needed: {2}N\nForce Used: {3}N\nCurrent Velocity: {4}m/s", (p.staticFriction + 0.2f) / 2.0f, (p.dynamicFriction + 0.1f) / 2.0f, 10f * 9.81f * (p.staticFriction + 0.2f) / 2f, forceUsed, rb.velocity.magnitude);
    }

    void IncreaseFriction()
    {
        p.dynamicFriction += 0.1f;
        p.staticFriction += 0.1f;
        p.dynamicFriction = Mathf.Clamp(p.dynamicFriction, 0.1f, 0.9f);
        p.dynamicFriction = Mathf.Round(p.dynamicFriction * 10.0f) * 0.1f;
        p.staticFriction = Mathf.Clamp(p.staticFriction, 0.2f, 1f);
        p.staticFriction = Mathf.Round(p.staticFriction * 10.0f) * 0.1f;
    }

    void DecreaseFriction()
    {
        p.dynamicFriction -= 0.1f;
        p.staticFriction -= 0.1f;
        p.dynamicFriction = Mathf.Clamp(p.dynamicFriction, 0.1f, 0.9f);
        p.dynamicFriction = Mathf.Round(p.dynamicFriction * 10.0f) * 0.1f;
        p.staticFriction = Mathf.Clamp(p.staticFriction, 0.2f, 1f);
        p.staticFriction = Mathf.Round(p.staticFriction * 10.0f) * 0.1f;
    }
}
