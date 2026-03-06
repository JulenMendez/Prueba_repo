using System.Linq;
using UnityEngine;

public class ColorThem : MonoBehaviour
{

    public Color color;

    MeshRenderer[] meshRendererArray;

    public bool findByTag;
    public string tagToFind;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (findByTag)
        {
            
            GameObject[] tempArray = GameObject.FindGameObjectsWithTag(tagToFind);
            meshRendererArray = new MeshRenderer[tempArray.Length];
            foreach (GameObject item in tempArray)
            {
                MeshRenderer meshRenderer = item.GetComponent<MeshRenderer>();
                if (meshRenderer != null) 
                {
                    meshRendererArray.Append<MeshRenderer>(meshRenderer);
                }
            }
        }
        else
        {
            meshRendererArray = FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None);

        }

    }

    // Update is called once per frame
    void Update()
    {
        foreach (MeshRenderer meshRenderer in meshRendererArray)
        {
            meshRenderer.material.color = color;
        }
        
    }
}
