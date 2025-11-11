using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FrictionValues : MonoBehaviour
{
    [SerializeField] private Button increase;
    [SerializeField] private Button decrease;
    [SerializeField] private float staticF;
    [SerializeField] private float kineticF;
    public (float, float) Frictions
    {
        get
        {
            return (staticF, kineticF);
        }
        set
        {
            staticF = value.Item1;
            kineticF = value.Item2;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        increase.onClick.AddListener(IncreaseFriction);
        decrease.onClick.AddListener(DecreaseFriction);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void IncreaseFriction()
    {
        kineticF += 0.1f;
        staticF += 0.1f;
        kineticF = Mathf.Clamp(kineticF, 0.1f, 0.9f);
        kineticF = Mathf.Round(kineticF * 10.0f) * 0.1f;
        staticF = Mathf.Clamp(staticF, 0.2f, 1f);
        staticF = Mathf.Round(staticF * 10.0f) * 0.1f;
    }

    void DecreaseFriction()
    {
        kineticF -= 0.1f;
        staticF -= 0.1f;
        kineticF = Mathf.Clamp(kineticF, 0.1f, 0.9f);
        kineticF = Mathf.Round(kineticF * 10.0f) * 0.1f;
        staticF = Mathf.Clamp(staticF, 0.2f, 1f);
        staticF = Mathf.Round(staticF * 10.0f) * 0.1f;
    }
}
