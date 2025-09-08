using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    // Start is called before the first frame update
    Material material1;
    public Material glass;
    void Start()
    {
        material1 = GetComponent<MeshRenderer>().material;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("cambio");
        gameObject.GetComponent<MeshRenderer>().material = glass;
    }
    private void OnCollisionExit(Collision collision)
    {
        gameObject.GetComponent<MeshRenderer>().material = material1;
    }
}
