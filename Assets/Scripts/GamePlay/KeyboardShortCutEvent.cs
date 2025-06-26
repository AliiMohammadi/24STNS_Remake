using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyboardShortCutEvent : MonoBehaviour 
{
	public UnityEngine.Events.UnityEvent OnEnterPress;
	public UnityEngine.Events.UnityEvent OnEscPress;

	void Update () 
	{
		if(Input.GetKey(KeyCode.Return))
			OnEnterPress.Invoke();
		if (Input.GetKey(KeyCode.Escape))
			OnEscPress.Invoke();
	}
}
