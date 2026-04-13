using System;
using System.Collections.Generic;
using UnityEngine;

public class AttackZone : MonoBehaviour
{
    [SerializeField] private float punchForce = 1000f;
    private HashSet<Collider2D> hitColliders = new();
    private LayerMask playerLevel;
    [SerializeField] private Collider2D parentCollider;

    private void Awake()
    {
        playerLevel = LayerMask.NameToLayer("Player");
    }

    private void OnEnable() => hitColliders.Clear();

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (!hitColliders.Add(other)) return;

        var rb = other.attachedRigidbody;
        if (rb is null) return;

        rb.AddForceX(punchForce * parentCollider.transform.localScale.x);
    }
}