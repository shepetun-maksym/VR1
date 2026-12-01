using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        WebCamTexture cam = new WebCamTexture("Logi C270 HD WebCam", 1280, 720, 30);
        GetComponent<Renderer>().material.mainTexture = cam;
        cam.Play();


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
