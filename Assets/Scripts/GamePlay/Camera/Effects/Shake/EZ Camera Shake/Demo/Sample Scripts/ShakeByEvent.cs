using EZCameraShake;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShakeByEvent : MonoBehaviour 
{
    public float Magnitude = 2f;
    public float Roughness = 10f;
    public float FadeOutTime = 5f;

    public void Shake()
    {
        Shake(Magnitude,Roughness,FadeOutTime);
    }
    public void Shake(float Magnitude, float Roughness, float FadeOutTime)
    {
        CameraShaker.Instance.ShakeOnce(Magnitude, Roughness, 0, FadeOutTime);
    }
}
