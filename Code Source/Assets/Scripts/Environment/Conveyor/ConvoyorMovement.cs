using System.Collections.Generic;
using UnityEngine;

public class ConvoyorMovement : MonoBehaviour
{
    private float _speed = 2f;
    private List<Rigidbody> _transportedObjects = new();

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Transportable") && other.attachedRigidbody != null)
        {
            if (!_transportedObjects.Contains(other.attachedRigidbody))
            {
                _transportedObjects.Add(other.attachedRigidbody);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.attachedRigidbody != null)
        {
            _transportedObjects.Remove(other.attachedRigidbody);
        }
    }

    private void FixedUpdate()
    {
        _transportedObjects.RemoveAll(rb => rb == null);

        foreach (var rb in _transportedObjects)
        {
            if (rb != null)
            {
                rb.MovePosition(rb.position + -transform.forward * _speed * Time.fixedDeltaTime);
            }
        }
    }
}