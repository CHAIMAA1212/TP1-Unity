using UnityEngine;

public class ObjectClick : MonoBehaviour
{
    private Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();
    }

    void OnMouseDown()
    {
        rend.material.color = Color.red;
        Debug.Log("Objet cliqué : " + gameObject.name);
    }
}