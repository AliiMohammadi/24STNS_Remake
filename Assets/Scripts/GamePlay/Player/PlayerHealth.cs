using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour 
{
	public uint Health;
	public uint Armmor;

	public AudioClip ArrmorBreakSound;

	public void TakeDamage(uint damage)
	{
		if (Armmor > 0)
		{
			Armmor -= damage;

			if (Armmor == 0)
                SoundPlayer.PlayAudio(ArrmorBreakSound, 0.6f, UnityEngine.Random.Range(0.9701f, 1.0701f));

        }
        else
			Health -= damage;

        if (Health == 0)
			Die();
	}

	public void Die()
	{
        GameController.instance.GameOver();
    }
}
