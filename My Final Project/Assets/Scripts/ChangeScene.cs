using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ChangeScene : MonoBehaviour
{
    [SerializeField] private string sceneName;
    // Start is called before the first frame update
    void Start()
    {
        GetComponent<Button>().onClick.AddListener(Change);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void Change()
    {
        SceneManager.LoadScene(sceneName);
    }
}
