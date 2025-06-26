using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomDropParticle : Drop 
{

    public Vector2 InitialForceRangeStart;
    public Vector2 InitialForceRangeEnd;

    public float InitialTorqueRangeStart;
    public float InitialTorqueRangeEnd;

    public int MaxhitcountRangeStart;
    public int MaxhitcountRangeEnd;

    protected override void Start()
    {
        InitialForce = RandomVector(InitialForceRangeStart,InitialForceRangeEnd);
        InitialTorque = Random.Range(InitialTorqueRangeStart, InitialTorqueRangeEnd);
        Maxhitcount = Random.Range(MaxhitcountRangeStart, MaxhitcountRangeEnd);
        BounceForce = new Vector2(InitialForce.x, BounceForce.y);

        base.Start();
    }

    Vector2 RandomVector(Vector2 start,Vector2 end)
    {
        return new Vector2(Random.Range(start.x,end.x), Random.Range(start.y, end.y));
    }
}
