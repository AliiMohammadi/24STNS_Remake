using STNS.Networking;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class ClassicMode
{

    PlayerData onlineplayrposition;

    float Steps
    {
        get
        {
            return Mathf.Abs(GameController.instance.PlayerPosition.position.y - StartYstep);
        }
    }

    ObjectSpawner spawner;

    float StartYstep;
    bool Gamestarted;
    bool SpawnedUzi;

    bool Rained;

    int RandomRainstart;
    int NextLighning;

    uint DefualtMagAmount;

    float teen, normal;

    int OnlineupdateFreqientli = 20;

    int lastUpdateScore;

    void TriggerAfter(ulong score, Action act)
    {
        if (Score == score)
            act();
    }

    void RewardWeaponsCheck()
    {
        int record = SaveAndLoad.TopRecord;

        if (record >= 700)
            Glock45Reward.SetActive(true);
        else
            Destroy(Glock45Reward);

        if (record >= 1000)
            Colt1911Reward.SetActive(true);
        else
            Destroy(Colt1911Reward);
        if (record >= 2000)
            UZIReward.SetActive(true);
        else
            Destroy(UZIReward);

        if (record >= 1500)
            FriendlyBanditReward.SetActive(true);
        else
            Destroy(FriendlyBanditReward);
    }
    void HideMenu()
    {
        MenuUI.SetActive(false);
        GamePlayUI.SetActive(true);
    }
    void RestartWeapon()
    {
        GameController.instance.PlayerWeapon.Ammo = GameController.instance.PlayerWeapon.Weapons[0].MagCapacity;
        GameController.instance.PlayerWeapon.Mags = DefualtMagAmount;
    }

    void RandomSpawn()
    {
        if ((int)(Steps % StepSpawn) == 0)
            spawner.SpawnRandom();

    }
    void NightDencitySet()
    {
        float distance = Steps / DarknesScale;

        if (distance > 220)
            return;


        float Co = (255 - distance) / 255;
        float light = (1 / (((255 - distance)) / 35)) * 60;


        DarknessMaterial.color = new Color(Co, Co, Co);

        if (light > 10)
            PlayerLight.range = light;
    }
    void MusicSet()
    {
        if (State == GameState.Normal)
            GameController.instance.Musicmanager.PlayMusic("thesues");

    }
    void CheckWeaponStates()
    {
        if (!SpawnedUzi && Score > (ulong)SpawnUZIAt)
        {
            SpawnedUzi = true;
            spawner.SpawnItem(spawner.Objects[2]);
        }
    }
    void SetRain()
    {

        if (Score > (ulong)RandomRainstart)
        {
            Rained = true;

            if (!Rain1.activeSelf)
            {
                Rain1.SetActive(true);
                RainSound.SetActive(true);
            }
            else if (Score > (ulong)RandomRainstart + 30)
            {
                Rain2.SetActive(true);
            }
            else if (Score > (ulong)RandomRainstart + 60)
            {
                Rain3.SetActive(true);
            }
        }
    }
    void SparkLightning()
    {
        if (!Rained)
            return;

        if ((long)Score < NextLighning)
            return;

        Lightning.SetActive(false);
        Lightning.SetActive(true);

        NextLighning = (int)UnityEngine.Random.Range(Score, Score + 100);
    }

    void ReleasTeenCokcroaches()
    {
        spawner.Objects[12].SpawnProbeblity = spawner.Objects[0].SpawnProbeblity / 3;
    }
    void RelaseBandits()
    {
        spawner.Objects[13].SpawnProbeblity = 0.2f;
    }
    void RelaseBandit2()
    {
        spawner.Objects[15].SpawnProbeblity = 0.2f;
    }
    void ReleaseArmmorItem()
    {
        spawner.Objects[14].SpawnProbeblity = 0.2f;
    }
    void ReleaseWoodCockroach()
    {
        spawner.Objects[16].SpawnProbeblity = spawner.Objects[0].SpawnProbeblity / 6;
    }
    void ReleaseRinoCockroach()
    {
        spawner.Objects[17].SpawnProbeblity = spawner.Objects[0].SpawnProbeblity / 6;
    }
    void EnableCockroaches(bool enable)
    {
        if (!enable)
        {
            normal = spawner.Objects[0].SpawnProbeblity;
            teen = spawner.Objects[12].SpawnProbeblity;
            spawner.Objects[0].SpawnProbeblity = spawner.Objects[13].SpawnProbeblity = 0;
        }
        if (enable)
        {
            spawner.Objects[0].SpawnProbeblity = normal;
            spawner.Objects[12].SpawnProbeblity = teen;
        }
    }
    void GenerateOnlinePlayers()
    {
        if (onlineplayrposition.CurrentScore <= 5)
            return;

        if (State == GameState.Pvp)
        return;

        State = GameState.Pvp;
        GameController.instance.Musicmanager.PlayMusic("hell");

        print("PVP");

        GameObject onlineplayer = spawner.SpawnItem(spawner.Objects[18]);

        onlineplayer.GetComponent<Bandit>().OnDeath.AddListener(() =>
        {
            onlineplayrposition = new PlayerData();
            State = GameState.Normal;
            GameController.instance.Musicmanager.PlayMusic("thesues");
        });
    }
    PlayerData FindNearestplayer(GameData data)
    {

        List<PlayerData> players = data.GetOnlinePlayers();

        PlayerData p = new PlayerData();

        if (players.Count == 0)
            return p;

        PlayerData playerdata = GameController.instance.Networkmanager.playerData;

        if (playerdata.IsOnline)
            players.Remove(playerdata);

        uint nearest = uint.MaxValue;

        foreach (var item in players)
        {
            int s = (int)(item.CurrentScore - Score);

            if(s != 0)
                if (s < nearest)
                {
                    nearest = (uint)s;
                    p = item;
                }
        }

        return p;
    }
}
