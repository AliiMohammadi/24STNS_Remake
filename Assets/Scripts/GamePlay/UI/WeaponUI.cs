using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WeaponUI : MonoBehaviour 
{
    public Text WeaponText;
    public GameObject ArmmorImage;

    void Update()
    {
        UpdateElements();
    }

    public void UpdateElements()
    {
        uint ammo = GameController.instance.PlayerWeapon.Ammo;
        uint mag = GameController.instance.PlayerWeapon.Mags;
        uint arm = GameController.instance.PlayerHealth.Armmor;

        WeaponText.text = ammo + "\\" + mag;

        ArmmorImage.SetActive(arm > 0);
    }
}
