using Mono.Cecil;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BSP : MonoBehaviour
{
    public int[,] dungeon;
    int size;
    int minRoomSize = 30;
    public int multiplicador=1;
    List<RectInt> nodes = new List<RectInt>();

    //no confundir con nodes
    List<Node> nodos = new List<Node>();
    

    public GameObject salaPrefab;    


    List<GameObject> salas = new List<GameObject>();

    //string log = "";
    void Start()
    {
        BSP b = new BSP(129);
        
        StartCoroutine(logs());
    }
    IEnumerator logs()
    {
        yield return new WaitForSeconds(1);


        /*int idRoom = 0;
        foreach (RectInt n in nodes)
        {
            p.Add(idRoom, false);
            idRoom++;
            log += "\nrId: " + idRoom-- + "/conect?: " + p[idRoom];
        }*/



        
        /*foreach (GameObject sala in salas)
        {
            sala.transform.SetParent(transform, true);
        }*/
    }
    public BSP(int size)
    {
        this.size = size;
        dungeon = new int[size, size]; // 0 = muro, 1 = suelo
        
        Generate();
        Dictionary<int, RectInt> p = new Dictionary<int, RectInt>();
        string log = "";
        int idRoom = 0;
        for (int i = 0; i < nodes.Count; i++)
        {
            p.Add(idRoom, nodes[i]);
            log += "\nrId: " + idRoom + "/conect?: " + p[idRoom];
            idRoom++;
        }
        Paths(p);
        
        List<GameObject> pasillos = new List<GameObject>();
        GameObject pasilloPrefab = (GameObject)Resources.Load("pasillo");
        GameObject caminos = new();
        for (int i=0;i<size;i++)
        {
            for (int j=0;j<size;j++)
            {
                if (dungeon[i,j]==2)
                {
                    GameObject sala = Instantiate(pasilloPrefab);
                    sala.name = "pasillo" + (i + j);
                    sala.transform.SetParent(caminos.transform);
                    sala.transform.position = new Vector3(i, 0, j);
                    sala.transform.localScale = new Vector3(0.8f, 3, 0.8f);
                    pasillos.Add(sala);
                }
            }
        }
        
        foreach (GameObject pd in pasillos)
        {
            
        }

        
        for (int i = 0; i < size; i++)
        {
            string l = "";
            for (int j = 0; j < size; j++)
            {
                //Debug.Log(dungeon[i, j]);
                l+=dungeon[i,j].ToString();
            }
            //Debug.Log(l);
            
            log += "\n"+l;
            
        }
        log += "\nhabitaciones totales: " + nodes.Count;
        log += "\nhabitacion 1: pos:" +nodes.First().x+"/"+nodes.First().y+" tam: "+nodes.First().width+"/"+ nodes.First().height;        

        
        File.WriteAllText(Application.dataPath + "/dungeon.txt", log);
    }    
    void Generate()
    {
        Node root = new Node(0, 0, size, size, nodos);
        Split(root);
        CreateRooms(root,nodes);
        salaPrefab = (GameObject)Resources.Load("bloque");

        List<GameObject> s = new List<GameObject>();
        GameObject parent = new();
        foreach (RectInt node in nodes)
        {
            GameObject sala = Instantiate(salaPrefab);
            sala.transform.SetParent(parent.transform);
            sala.transform.position = new Vector3(node.x,0,node.y);
            sala.transform.localScale = new Vector3(node.width*multiplicador,5,node.height*multiplicador);
            
            s.Add(sala);            
        }
        
        foreach (GameObject a in s)
        {
            
        }

        

    }
    void Split(Node node)
    {
        if (node.width > minRoomSize * 2 || node.height > minRoomSize * 2)
        {
            bool splitVertical = node.width > node.height;
            if (splitVertical)
            {
                int splitX = Random.Range(minRoomSize, node.width - minRoomSize);
                node.left = new Node(node.x, node.y, splitX, node.height, nodos);
                node.right = new Node(node.x + splitX, node.y, node.width - splitX, node.height, nodos);
            }
            else
            {
                int splitY = Random.Range(minRoomSize, node.height - minRoomSize);
                node.left = new Node(node.x, node.y, node.width, splitY, nodos);
                node.right = new Node(node.x, node.y + splitY, node.width, node.height - splitY,nodos);
            }

            Split(node.left);
            Split(node.right);
        }
    }
    void CreateRooms(Node node,List<RectInt> list)
    {
        if (node.left == null && node.right == null)
        {
            // Crear sala
            int roomWidth = Random.Range(minRoomSize, node.width - 2);
            int roomHeight = Random.Range(minRoomSize, node.height - 2);

            int roomX = node.x + Random.Range(1, node.width - roomWidth - 1);
            int roomY = node.y + Random.Range(1, node.height - roomHeight - 1);

            node.room = new RectInt(roomX, roomY, roomWidth, roomHeight);
            list.Add((RectInt)node.room);
            // Pintar en matriz
            for (int x = roomX; x < roomX + roomWidth; x++)
            {
                for (int y = roomY; y < roomY + roomHeight; y++)
                {
                    dungeon[x, y] = 1;
                }
            }

        }
        else
        {
            if (node.left != null) CreateRooms(node.left,nodes);
            if (node.right != null) CreateRooms(node.right,nodes);

            if (node.left?.room != null && node.right?.room != null)
            {
                //Debug.Log("VALORNODOVALUE"+node.left.room.Value);
                //ConnectRooms(node.left.room.Value, node.right.room.Value);
            }
        }
    }

    void Paths(Dictionary<int, RectInt> p)
    {
        //Debug.Log("p count: "+p.Count);
        //Debug.Log(nodos.Last().left.room.Value);
        //Debug.Log("VALORRECTINTNOMAS" + nodes.First());
        for (int i = 0;i<p.Count;i++)
        {            
           ConnectRooms(p[i], p[Random.Range(i,p.Count)]);
            //Debug.Log("p : " + i + "/" + p[i]);
        }

    }
    void ConnectRooms(RectInt a, RectInt b)
    {
        //Vector2Int pointA = new Vector2Int((int)a.center.x, (int)a.center.y);
        //Vector2Int pointB = new Vector2Int((int)b.center.x, (int)b.center.y);
        for (int k = 0; k < Random.Range(1, 2); k++) // 1 a 2 pasillos
        {
            Vector2Int pointA = new Vector2Int((int)Random.Range(a.xMin, a.xMax), (int)Random.Range(a.yMin, a.yMax));
            Vector2Int pointB = new Vector2Int((int)Random.Range(b.xMin, b.xMax), (int)Random.Range(b.yMin, b.yMax));

            //Debug.Log("pa: "+pointA);
            //Debug.Log("pb: "+pointB);

            for (int x = Mathf.Min(pointA.x, pointB.x); x <= Mathf.Max(pointA.x, pointB.x); x++)
            {
                if (dungeon[x, pointA.y] == 0)
                {
                    dungeon[x, pointA.y] = 2;
                }
                
                    
                //Debug.Log("x: "+ x + "/limni: " + Mathf.Max(pointA.x, pointB.x));
                //Debug.Log("heyhey ");
            }
                

            for (int y = Mathf.Min(pointA.y, pointB.y); y <= Mathf.Max(pointA.y, pointB.y); y++)
            {
                
                if (dungeon[pointB.x, y] == 0)
                {
                    dungeon[pointB.x, y] = 2;
                }
                
            }
                //
            /*if (Random.value < 0.5f)
            {
                for (int x = Mathf.Min(pointA.x, pointB.x); x <= Mathf.Max(pointA.x, pointB.x); x++)
                    dungeon[x, pointA.y] = 1;

                for (int y = Mathf.Min(pointA.y, pointB.y); y <= Mathf.Max(pointA.y, pointB.y); y++)
                    dungeon[pointB.x, y] = 1;
            }
            else
            {
                for (int y = Mathf.Min(pointA.y, pointB.y); y <= Mathf.Max(pointA.y, pointB.y); y++)
                    dungeon[pointA.x, y] = 1;

                for (int x = Mathf.Min(pointA.x, pointB.x); x <= Mathf.Max(pointA.x, pointB.x); x++)
                    dungeon[x, pointB.y] = 1;
            }*/
        }
        //Vector2Int pointA = new Vector2Int((int)Random.Range(a.center.x-2, a.center.x+2), (int)Random.Range(a.center.y - 2, a.center.y + 2));
        //Vector2Int pointB = new Vector2Int((int)Random.Range(b.center.x - 2, b.center.x + 2), (int)Random.Range(b.center.y - 2, b.center.y + 2));


        /*
        for (int x = Mathf.Min(pointA.x, pointB.x); x <= Mathf.Max(pointA.x, pointB.x); x++)
            dungeon[x, pointA.y] = 1;

        for (int y = Mathf.Min(pointA.y, pointB.y); y <= Mathf.Max(pointA.y, pointB.y); y++)
            dungeon[pointB.x, y] = 1;      
        */
    }

    
    
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene("SampleScene");
        }
    }
}
public class Node
{
    public int x, y, width, height;
    public Node left, right;
    public RectInt? room;

    public Node(int x, int y, int width, int height,List<Node> nodos)
    {
        this.x = x; this.y = y; this.width = width; this.height = height;
        nodos.Add(this);
    }
}
