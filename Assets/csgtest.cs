using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sabresaurus.SabreCSG;

public class csgtest : MonoBehaviour
{
    public Vector3 scaleCube1=Vector3.one;
    public Vector3 posCube1=Vector3.one;

    public Vector3 scaleCube2=Vector3.one;
    public Vector3 posCube2 = Vector3.one;

    public Material subs;

    [ContextMenu("TEST")]
    void TEST()
    {
        CSGModel csgModel = GetComponent<CSGModel>();
        

        csgModel.transform.DestroyChildrenImmediate();

        GameObject brushObject = new GameObject("Brush");

        brushObject.transform.parent = csgModel.transform;

        PrimitiveBrush brushComponent = brushObject.AddComponent<PrimitiveBrush>();

        brushComponent.BrushType = PrimitiveBrushType.Cube;
        brushComponent.transform.localScale = scaleCube1;
        brushComponent.transform.position = posCube1;

        //
        GameObject brushObject2 = new GameObject("Brush2");

        brushObject2.transform.parent = csgModel.transform;

        PrimitiveBrush brush2 = brushObject2.AddComponent<PrimitiveBrush>();

        brush2.BrushType = PrimitiveBrushType.Cube;
        brush2.transform.localScale = scaleCube2;
        brush2.transform.position = posCube2;
        brush2.Mode = CSGMode.Subtract;
        
        

        //brushComponent.RebuildVolume();
        
        csgModel.Build(true,true);
        //csgModel.Build();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
