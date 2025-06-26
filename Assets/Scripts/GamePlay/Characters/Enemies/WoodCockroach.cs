using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WoodCockroach : Cockroach 
{
    [Range(0,100)]
    public int FlyProbiblity;
    [Range(1.5000f, 6.0000f)]
    public float DistanceToStartFlying = 1.5000f;
    public float FlyExtraSpeed;

    protected AudioSource FlySound;

    bool allowedtofly;
    bool FlyStatuas;

    protected override void Start()
    {
        base.Start();
        FlySound = GetComponent<AudioSource>();
        allowedtofly = Random.Range(1,100) <= FlyProbiblity;
    }
    protected override void ChaseTarget(Transform target)
    {
        base.ChaseTarget(target);

        if (CanFly(target))
            Fly();
    }

    public virtual void Fly()
    {
        if (FlyStatuas)
            return;

        animator.SetBool("IsFlying", true);
        Speed = Speed + FlyExtraSpeed;
        RotationSpeed = 0.5f;
        FlySound.Play();
        FlyStatuas = true;
    }

    bool CanFly(Transform target)
    {
        if (!allowedtofly)
            return false;

        float dis = Vector2.Distance(transform.position, target.position);
        float leastdist = 0.0000f;
        leastdist = Random.Range(DistanceToStartFlying, DistanceToStartFlying + 2f);


        return (dis <= leastdist);
    }
}
