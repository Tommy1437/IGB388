using TMPro;
using UnityEngine;

public class FloatingHealText : MonoBehaviour
{
    public TextMeshPro textMesh;
    public float moveSpeed = 0.5f;
    public float lifeTime = 1.2f;

    public void SetText(string value)
    {
        if (textMesh != null)
            textMesh.text = value;
    }

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.position += Vector3.up * moveSpeed * Time.deltaTime;

        if (Camera.main != null)
        {
            transform.forward = Camera.main.transform.forward;
        }
    }
}