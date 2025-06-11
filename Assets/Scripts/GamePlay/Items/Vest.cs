using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Vest : TemproryObject
{
    public AudioClip PickSound;
    public uint Armmor;

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.tag != "Player")
            return;

        if(GameController.instance.PlayerHealth.Armmor == 0)
            GameController.instance.PlayerHealth.Armmor = Armmor;

        SoundPlayer.PlayAudio(PickSound);
        Destroy(gameObject);
    }
}
