using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChangeDrag : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI panel;
    [SerializeField] private Button increaseDrag;
    [SerializeField] private Button decreaseDrag;
    [SerializeField] private Button addMass;
    [SerializeField] private Button minusMass;
    private Rigidbody rb;
    // Start is called before the first frame update
    void Start()
    {
        increaseDrag.onClick.AddListener(IncreaseDrag);
        decreaseDrag.onClick.AddListener(DecreaseDrag);
        minusMass.onClick.AddListener(MinusMass);
        addMass.onClick.AddListener(AddMass);
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.mass = Mathf.Round(rb.mass);
        panel.text = string.Format("Velocity: {0}m/s\nDrag: {1}\nMass: {2}kg", rb.velocity.magnitude, rb.drag, rb.mass);
    }

    void IncreaseDrag()
    {
        rb.drag += 1;
    }

    void DecreaseDrag()
    {
        rb.drag -= 1;
        rb.drag = Mathf.Clamp(rb.drag, 1, Mathf.Infinity);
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
