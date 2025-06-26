using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameObjectFollower : MonoBehaviour 
{
	public GameObject Target;

	void Update () 
	{
		transform.position = Target.transform.position;
	}
}
