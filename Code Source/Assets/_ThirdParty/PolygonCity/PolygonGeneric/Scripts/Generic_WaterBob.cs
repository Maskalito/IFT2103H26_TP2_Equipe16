using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Generic_WaterBob : MonoBehaviour
{
    public float bobbingHeight = 0.08f;
    public float bobbingSpeed = 1.5f;
    public float rotationAmount = 0.8f;
    public bool randomOffset = true;
    public Vector2 randomRange = new Vector2(0.1f, 1f);
    private Vector3 startPos;
    private Quaternion startRotation;

    void Start()
    {
        startPos = transform.position;
        startRotation = transform.rotation;

        if (randomOffset)
        {
            bobbingSpeed += UnityEngine.Random.Range(randomRange.x, randomRange.y);
            rotationAmount += UnityEngine.Random.Range(randomRange.x, randomRange.y);
        }
    }

    void Update()
    {
        float newY = startPos.y + Mathf.Sin(Time.time * bobbingSpeed) * bobbingHeight;
        Vector3 newPos = new Vector3(transform.position.x, newY, transform.position.z);
        transform.position = newPos;

        float rotationX = Mathf.Sin(Time.time * bobbingSpeed * 0.5f) * rotationAmount;
        float rotationY = Mathf.Sin(Time.time * bobbingSpeed * 0.7f) * rotationAmount;
        float rotationZ = Mathf.Sin(Time.time * bobbingSpeed * 0.9f) * rotationAmount;

        Quaternion incrementalRotation = Quaternion.Euler(rotationX, rotationY, rotationZ);
        transform.rotation = startRotation * incrementalRotation;
    }
}
