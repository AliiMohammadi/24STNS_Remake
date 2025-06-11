using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// کلاس برای افکت ایتمی که روی پلیر تاثیر میزاره
/// </summary>
public class ItemEffct : MonoBehaviour 
{
    /// <summary>
    /// گیم ابجکتی که به دنبالش میره
    /// </summary>
    [HideInInspector]
    public GameObject Parent;

    void Update ()
    {
        FollowParent();
    }

    void FollowParent()
    {
        transform.position = Parent.transform.position;
    }

    public void Distraction()
    {
        Destroy(gameObject);
    }
}
