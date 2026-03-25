using UnityEngine;

public class ShieldFlow : MonoBehaviour
{
    public float speedX = 0.1f;
    public float speedY = 0.1f;

    private Material mat;

    void Start()
    {
        mat = GetComponent<Renderer>().material;
    }

    void Update()
    {
        float offsetX = Time.time * speedX;
        float offsetY = Time.time * speedY;
        mat.SetTextureOffset("_BaseMap", new Vector2(offsetX, offsetY));
    }
}