using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CameraSideSmoth : MonoBehaviour 
{
	public Transform Target;

    float XdomainMin = -0.8f;
    float XdomainMax = 0.82f;

	void FixedUpdate () 
    {
		FollowTarget(Target);
	}

	void FollowTarget(Transform target)
	{
		Vector2 pos;
		float speed = 0.02f;
        pos.x = transform.position.x;
		pos.y = target.position.y + 4.97f;

        if (IsInDomain())
			pos.x = Mathf.Lerp(transform.position.x, target.position.x,speed);
		else
		{
			if(Target.position.x < XdomainMin)
				pos.x = Mathf.Lerp(transform.position.x, XdomainMin, speed);
            else if(Target.position.x > XdomainMax)
                pos.x = Mathf.Lerp(transform.position.x, XdomainMax, speed);
        }

		transform.position = new Vector3(pos.x,pos.y,transform.position.z);
    }

    bool IsInDomain()
    {
        return (Target.position.x >= XdomainMin && Target.position.x <= XdomainMax);
    }
}
