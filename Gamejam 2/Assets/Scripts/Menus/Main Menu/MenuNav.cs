using UnityEngine;

public class MenuNav : MonoBehaviour
{
    public GameObject titleCanvas;
    public GameObject controlCanvas;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controlCanvas.SetActive(false);
        titleCanvas.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnClickControls()
    {
        controlCanvas.SetActive(true);
        titleCanvas.SetActive(false);
    }
    public void OnClickControlsReturn()
    {
        controlCanvas.SetActive(false);
        titleCanvas.SetActive(true);
    }

    
}
