using Sabresaurus.SabreCSG;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ProBuilder;
using Sabresaurus.SabreCSG;

public class pasillo : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject children1;
    public GameObject children2;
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
        if (collision.gameObject.tag.Equals("wall"))
        {
            Destroy(collision.gameObject);
            Destroy(children1);
            Destroy(children2);
            Destroy(gameObject);
        }else if (collision.gameObject.tag.Equals("sala"))
        {
            CSGModel csgModel = GetComponent<CSGModel>();

            if (csgModel==null)
            {
                csgModel = gameObject.AddComponent<CSGModel>();                
            }

            csgModel.transform.DestroyChildrenImmediate();

            GameObject pared = new GameObject("pared");
            GameObject pasillo = new GameObject("pasillo");

            pared.transform.parent = transform;
            pasillo.transform.parent = transform;

            PrimitiveBrush b1 = pared.AddComponent<PrimitiveBrush>();
            PrimitiveBrush b2 = pasillo.AddComponent<PrimitiveBrush>();
            b1.BrushType = PrimitiveBrushType.Cube;
            b2.BrushType = PrimitiveBrushType.Cube;

            b1.transform.position = pared.transform.position;
            b2.transform.position = pasillo.transform.position;

            b1.transform.localScale = pared.transform.localScale;
            b2.transform.localScale = pasillo.transform.localScale;

            b2.Mode = CSGMode.Subtract;

            

            csgModel.Build(true,true);

            gameObject.GetComponent<MeshRenderer>().enabled = false;
            collision.gameObject.GetComponent<MeshRenderer>().enabled = false;

            //Destroy(gameObject);
            //Destroy(collision.gameObject);

            //gameObject.GetComponent<MeshRenderer>().material = glass;
            //gameObject.GetComponent<BoxCollider>().enabled = false;
        }
    }
}
