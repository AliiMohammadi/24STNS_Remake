using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.Events;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.Purchasing.MiniJSON;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class ClassicMode : MonoBehaviour 
{

    public UnityEvent OnScoreChange;

    public enum GameState
    {
        NotStarted,Normal,Pvp,Over
    }

    public static ClassicMode instance;
    public ulong Score;

    public float StepSpawn;
    public float DarknesScale;

    public int MusicAt;

    public int SpawnUZIAt;

    public int StartRainAt;

    public Material DarknessMaterial;

    public Light PlayerLight;

    public GameObject Rain1;
    public GameObject Rain2;
    public GameObject Rain3;
    public GameObject RainSound;
    public GameObject Lightning;

    public GameObject Glock45Reward;
    public GameObject Colt1911Reward;
    public GameObject UZIReward;
    public GameObject FriendlyBanditReward;

    public GameObject GamePlayUI;
    public GameObject MenuUI;

    [HideInInspector]
    public GameState State;

    void Awake()
    {
        instance = this;
    }
    void Start()
    {

        onlineplayrposition = new STNS.Networking.PlayerData();

        State = GameState.NotStarted;

        Screen.SetResolution(1439,1080,true);

        spawner = FindObjectOfType<ObjectSpawner>();
        StartYstep = GameController.instance.PlayerPosition.position.y;
        //clock = FindObjectOfType<Clock>();

        DarknessMaterial.color = new Color(1,1,1);
        //clock.SetTime(new System.TimeSpan(7,30,0));

        RandomRainstart = (int)UnityEngine.Random.Range(StartRainAt, StartRainAt * 1.33f);

        NextLighning = (int)UnityEngine.Random.Range(RandomRainstart, RandomRainstart * 2.5f);

        DefualtMagAmount = GameController.instance.PlayerWeapon.Mags;
        GameController.instance.PlayerWeapon.Mags = uint.MaxValue;

        RewardWeaponsCheck();

        OnScoreChange.AddListener(UpdateScoreCounter);

        GameController.instance.Musicmanager.PlayMusic("alien");

    }
    void Update()
    {
        
        if (!Input.GetKeyDown(KeyCode.W))
            return;
        if (Gamestarted)
            return;

        Gamestarted = true;
        GameController.instance.OnStartGame.Invoke();
        State = GameState.Normal;

        HideMenu();
        RestartWeapon();
    }

    void OnGUI()
    {
        GUI.Label(new Rect(0, 0, 200, 200), "FPS: " + ((int)(1.0f / Time.smoothDeltaTime)).ToString());
    }

    public void AddScore()
    {
        Score++;
        OnScoreChange?.Invoke();
    }
    public void UpdateStepCounter()
    {
        if (State == GameState.Normal)
            RandomSpawn();

        
        if(lastUpdateScore + 10 < (int)Score)
            if (Mathf.Floor(Time.time % OnlineupdateFreqientli) == 0)
                if (State != GameState.Over)
                {
                    lastUpdateScore = (int)Score;
                    GameController.instance.Networkmanager.GetUpdateFromServer();
                }

        NightDencitySet();
    }
    public void UpdateOnlinePlayerPositon()
    {
        onlineplayrposition = FindNearestplayer(GameController.instance.Networkmanager.ClientData);

        print(onlineplayrposition.MacAddress + " , Score: " + onlineplayrposition.CurrentScore);
    }

    void UpdateScoreCounter()
    {
        TriggerAfter((ulong)MusicAt, MusicSet);

        SetRain();
        SparkLightning();

        CheckWeaponStates();

        TriggerAfter(150, RelaseBandit2);
        TriggerAfter(150, RelaseBandit2);
        TriggerAfter(150, ReleaseArmmorItem);
        TriggerAfter(200, ReleaseRinoCockroach);
        TriggerAfter(350, ReleaseWoodCockroach);
        TriggerAfter(400, RelaseBandits);
        TriggerAfter(450, ReleasTeenCokcroaches);

        TriggerAfter(onlineplayrposition.CurrentScore, GenerateOnlinePlayers);
    }

    public void GameOver()
    {
        State = GameState.Over;

        GameController.instance.Musicmanager.StopAllMusic();

        SaveAndLoad.LastRecord = (int)Score;

        if (SaveAndLoad.TopRecord < (int)Score)
            SaveAndLoad.TopRecord = (int)Score;
    }
    public void Restart()
    {
        if (!Gamestarted)
            return;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
