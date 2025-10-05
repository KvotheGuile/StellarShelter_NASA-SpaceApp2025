using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ChangeMultipleColliders : MonoBehaviour
{
    [SerializeField] Collider2D mainCollider;
    List<Collider2D> otherColliders;

    private void Start()
    {
        otherColliders = GetComponents<Collider2D>().ToList();
        InvokeRepeating("Check", 0.5f, 0.15f);
    }

    void Check()
    {
        bool isTrigger = mainCollider.isTrigger;

        foreach (Collider2D coll in otherColliders)
        {
            if (coll == mainCollider) continue;
            coll.isTrigger = isTrigger;
        }

    }

}
