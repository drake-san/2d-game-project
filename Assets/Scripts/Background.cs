using UnityEngine;

public class Background : MonoBehaviour
{
    public float speed = 0.1f;
    private Vector2 initialPosition;
    private float endPosition = -164f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        initialPosition = transform.position;
    }

    // Update is called once per frame
    private void Update()
    {
        transform.Translate(new Vector2(-speed, 0));

        if (transform.position.x <= endPosition)
            transform.position = initialPosition;
    }
}