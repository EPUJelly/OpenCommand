using UnityEngine;
using UnityEngine.U2D;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class TerrainGen : MonoBehaviour
{
    [SerializeField] private SpriteShapeController shape;
    [SerializeField] private float width;
    [SerializeField] private int hillCount;
    [SerializeField] private float maxH;
    [SerializeField] private float minH;
    private Spline spl;
    private List<Vector3> vertices = new List<Vector3>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        spl = shape.spline;
        GenTerrain();
    }

    private void GenTerrain()
    {
        vertices.Add(new Vector3(this.transform.position.x - width, this.transform.position.y, this.transform.position.z));
        for (int i = 0; i < hillCount-1; i++)
        {
            float posX = (remap(i * 10, 0, hillCount * 10, 0, hillCount)*2)-width;
            vertices.Add(new Vector3(this.transform.position.x +posX , this.transform.position.y + minH + Random.Range(0,maxH), this.transform.position.z));
        }
        vertices.Add(new Vector3(this.transform.position.x + width, this.transform.position.y, this.transform.position.z));
        spl.Clear();
        for(int i = 0; i < vertices.Count; i++)
        {
            spl.InsertPointAt(i, vertices[i]);
        }
        
    }

    float remap(float val, float low, float high, float low2, float high2)
    {
        return low2 + (val - low) * (high2 - low2) / (high - low);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
