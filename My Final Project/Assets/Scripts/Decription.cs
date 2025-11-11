using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Decription : MonoBehaviour
{
    [SerializeField] private GameObject description;
    private Button hide;
    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 0;
        hide = GetComponent<Button>();
        hide.onClick.AddListener(Hide);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Hide()
    {
        Physics.gravity = new Vector3(0, -9.81f, 0);
        description.SetActive(false);
        Time.timeScale = 1;
    }
}
