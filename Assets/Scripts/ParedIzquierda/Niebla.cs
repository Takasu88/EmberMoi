using UnityEngine;

public class Niebla : MonoBehaviour
{
    public float scrollSpeed = 0.02f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    
    }

    // Update is called once per frame
    void Update() 
{
    float offsetX = Time.time * scrollSpeed;
    // En URP, la textura principal a menudo se llama "_BaseMap" en lugar de "_MainTex"
    GetComponent<Renderer>().material.SetTextureOffset("_BaseMap", new Vector2(offsetX, 0));
}
}
