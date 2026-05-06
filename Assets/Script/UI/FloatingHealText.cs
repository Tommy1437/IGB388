using UnityEngine;
using TMPro;

public class FloatingHealText : MonoBehaviour
{
    public TextMeshPro textMesh;   // Text component

    public float moveSpeed = 3f; // Upward movement speed
    public float lifeTime = 1.2f;  // Time before destroy

    private float timer;

    void Start()
    {
        timer = lifeTime;
    }

    void Update()
    {
        // Move upward
        transform.position += Vector3.up * moveSpeed * Time.deltaTime;

        // Countdown
        timer -= Time.deltaTime;

        // Destroy when time is up
        if (timer <= 0f)
        {
            Destroy(gameObject);
        }
    }

    // Set displayed text
    public void SetText(string text)
    {
        if (textMesh != null)
        {
            textMesh.text = text;
        }
    }
}