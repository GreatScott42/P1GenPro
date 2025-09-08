using System.Collections.Generic;
using UnityEngine;

public class LSystemTurtle : MonoBehaviour
{
    public LSystemGenerator generator;
    public float length = 2f;
    public float angle = 25f;
    public GameObject branchPrefab;
    public GameObject hoja;

    void Start()
    {
        string sequence = generator.Generate();
        Debug.Log("Generated Sequence: " + sequence);
        Interpret(sequence);
    }

    void Interpret(string sequence)
    {
        Stack<TransformInfo> stack = new Stack<TransformInfo>();
        List<GameObject> list = new List<GameObject>();
        int index = 0;
        int lenght = sequence.Length;

        foreach (char c in sequence)
        {
            index++;
            if (c == 'F')
            {
                Vector3 startPos = transform.position;
                transform.Translate(Vector3.up * length);
                transform.Rotate(Vector3.up*Random.Range(0,361f));
                //angle = Random.Range(0f,26f);

                if (branchPrefab != null)
                {
                    GameObject branch = Instantiate(branchPrefab);
                    list.Add(branch);
                    //branch.transform.SetParent(transform);
                    //branch.transform.position = (startPos + transform.position) / 2f;
                    branch.transform.localPosition = (startPos + transform.position) / 2f;
                    branch.transform.up = transform.position - startPos;
                    branch.transform.localScale = new Vector3(0.1f, length / 2f, 0.1f);
                    if (index>=lenght*0.6)
                    {
                        GameObject h = Instantiate(hoja);
                        h.transform.localPosition = (startPos + transform.position) / 2f;
                        h.transform.localScale = Vector3.one*5f;
                        list.Add(h);
                    }
                    
                }
            }
            else if (c == '+')
            {
                //transform.Rotate(Vector3.forward * angle);
                float angl = 25f;
                if (Random.Range(0,2)==0)
                {
                    angl *= -1;
                }
                transform.Rotate(Vector3.forward * angl);
            }
            else if (c == '-')
            {
                //transform.Rotate(Vector3.forward * -angle);
                float angl = 25f;
                if (Random.Range(0, 2) == 0)
                {
                    angl *= -1;
                }
                //transform.Rotate(Vector3.left * -angle);
                transform.Rotate(Vector3.left * angl);
            }
            else if (c == '[')
            {
                stack.Push(new TransformInfo(transform.position, transform.rotation));
            }
            else if (c == ']')
            {
                TransformInfo ti = stack.Pop();
                transform.position = ti.position;
                transform.rotation = ti.rotation;
            }

        }
        foreach (GameObject rama in list)
        {
            rama.transform.SetParent(transform, true);

        }
        transform.localScale *= 0.8f;
    }

    private struct TransformInfo
    {
        public Vector3 position;
        public Quaternion rotation;

        public TransformInfo(Vector3 pos, Quaternion rot)
        {
            position = pos;
            rotation = rot;
        }
    }
}
