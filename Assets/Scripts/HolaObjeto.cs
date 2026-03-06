using UnityEngine;

public class HolaObjeto : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Hola, soy " + this.name + " y estoy en " + this.transform.position);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
