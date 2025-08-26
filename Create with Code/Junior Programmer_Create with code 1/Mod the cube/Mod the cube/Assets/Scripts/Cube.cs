using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cube : MonoBehaviour
{
    public MeshRenderer Renderer;
    public Material materials;
    
    void Start()
    {
        transform.position = new Vector3(4, 3, 2);
        transform.localScale = Vector3.one * 1.0f;
        
        Material materials = Renderer.material;
        
        materials.color = new Color(1.5f, 1.0f, 0.3f, 4.0f);
    }
    
    void Update()
    {
        transform.Rotate(20.0f * Time.deltaTime, 1.2f, 1.5f);
    }
}
