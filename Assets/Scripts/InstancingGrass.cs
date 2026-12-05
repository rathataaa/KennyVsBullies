using System.Collections.Generic;
using UnityEngine;

public class InstancingGrass : MonoBehaviour
{
    [SerializeField] Mesh grassMesh;
    [SerializeField] Material grassMaterial;
    [SerializeField] Renderer ground;         
    [SerializeField] Transform player;         
    [SerializeField] float renderRange = 20f;  
    [SerializeField] float spacing = 0.4f;     

    void Update()
    {
        RenderGrass();
    }

    void RenderGrass()
    {
        Bounds bounds = ground.bounds;   
        float height = bounds.max.y;   

        List<List<Matrix4x4>> matrices = new List<List<Matrix4x4>>();
        int batch = 0;
        matrices.Add(new List<Matrix4x4>());

        // Gem den fælles terning, som den er lige nu, så resten af spillet ikke bliver påvirket
        Random.State oldState = Random.state;

        // Fast frø, så græsset ligger samme sted hvert frame og ikke flimrer
        Random.InitState(42);

        for (float x = bounds.min.x; x < bounds.max.x; x += spacing)
        {
            for (float z = bounds.min.z; z < bounds.max.z; z += spacing)
            {
                float offsetX = Random.Range(-spacing / 2f, spacing / 2f);
                float offsetZ = Random.Range(-spacing / 2f, spacing / 2f);

                Vector3 position = new Vector3(x + offsetX, height, z + offsetZ);

                if (Vector2.Distance(new Vector2(player.position.x, player.position.z), new Vector2(x, z)) < renderRange)
                {
                    matrices[batch].Add(Matrix4x4.TRS(position, Quaternion.identity, Vector3.one));
                }

                if (matrices[batch].Count > 1000)
                {
                    batch++;
                    matrices.Add(new List<Matrix4x4>());
                }
            }
        }

        // Giv terningen tilbage, som den var, så spawneren får rigtige tilfældige tal igen
        Random.state = oldState;

        for (int i = 0; i <= batch; i++)
        {
            Graphics.DrawMeshInstanced(grassMesh, 0, grassMaterial, matrices[i]);
        }
    }
}
