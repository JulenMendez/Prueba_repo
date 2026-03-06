using UnityEngine;

public class prueba : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Llamada al start en " + this.name);
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("Llamando al update en " + this.name);
    }
}
