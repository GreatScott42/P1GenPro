using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ProBuilder;
using UnityEngine.ProBuilder.MeshOperations;
using UnityEngine.XR;
using Sabresaurus.SabreCSG;

public class sala : MonoBehaviour
{

    [ContextMenu("Execute")]
    void Execute()
    {

    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag.Equals("wall"))
        {
            
        }
    }
}
