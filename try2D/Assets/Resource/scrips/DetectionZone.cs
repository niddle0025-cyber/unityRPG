using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetectionZone : MonoBehaviour
{
    public List<Collider2D> detectedObjs = new List<Collider2D>();
    public float viewRadius = 3f;
    public LayerMask playerLayerMask;

    void Update()
    {
        detectedObjs.Clear(); // Ã¿Ö¡¸üÐÂ
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, viewRadius, playerLayerMask);
        foreach (var col in colliders)
        {
            detectedObjs.Add(col);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, viewRadius);
    }
}
