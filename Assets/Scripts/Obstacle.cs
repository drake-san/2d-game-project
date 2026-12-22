using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class Obstacle : MonoBehaviour
{
    public float minSize = 0.5f;
    public float maxSize = 2.0f;

    private Rigidbody2D rb;

    public float minSpeed = 250.0f;
    public float maxSpeed = 400.0f;

    public float maxTurnSpeed = 10.0f;

    public GameObject impactPrefab;

    private float timeBeforeSpawn;
    public float spawnInterval = 10f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        StartCoroutine(nameof(InstantiateObstacle));

        float randomSize = Random.Range(minSize, maxSize);
        transform.localScale = new Vector3(randomSize, randomSize, 1);

        float randomSpeed = Random.Range(minSpeed, maxSpeed) / randomSize;
        Vector2 randomDirection = Random.insideUnitCircle;

        rb = GetComponent<Rigidbody2D>();

        float torque = Random.Range(-maxTurnSpeed, maxTurnSpeed);

        rb.AddForce(randomDirection * randomSpeed);
        rb.AddTorque(torque);

        if (rb.linearVelocity.magnitude > maxSpeed)
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
    }

    // Update is called once per frame
    private void Update()
    {
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Vector2 contactPoint = collision.contacts[0].point;

        GameObject impact = Instantiate(impactPrefab, contactPoint, Quaternion.identity);

        Destroy(impact, .3f);
    }

    private IEnumerator InstantiateObstacle()
    {
        GetComponent<CircleCollider2D>().enabled = false;
        yield return new WaitForSeconds(1f);
        GetComponent<CircleCollider2D>().enabled = true;
    }
}