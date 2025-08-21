using EZCameraShake;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using STNS.Networking;

public class GameController : MonoBehaviour 
{

	public static GameController instance;

	public Transform PlayerPosition;
	public WeaopnController PlayerWeapon;
	public PlayerHealth PlayerHealth;
    public NetworkManager Networkmanager;

	public GUIpanelController PanelController;

	public ShakeByEvent CameraChaker;

	public List<Cockroach> cockroaches = new List<Cockroach>();
	public List<Bandit> Bandits = new List<Bandit>();

	public float EnemiesSpeed;

	public UnityEvent OnStartGame;
	public UnityEvent OnEnemyDie;
	public UnityEvent OnGameOver;

	void Awake()
	{
        instance = this;

        PanelController = FindObjectOfType<GUIpanelController>();
        PlayerWeapon = FindObjectOfType<WeaopnController>();
        PlayerHealth = FindObjectOfType<PlayerHealth>();
        CameraChaker = FindObjectOfType<ShakeByEvent>();
        Networkmanager = FindObjectOfType<NetworkManager>();
        cockroaches = FindObjectsOfType<Cockroach>().ToList();
    }
	void Start () 
    {
        Time.timeScale = 1;
    }

	public void KillCockRoach(GameObject enemy , int dieType)
	{
        if(dieType == 0)
            cockroaches.Where(x => x.gameObject.Equals(enemy)).First().Die();
        else if (dieType == 1)
            cockroaches.Where(x => x.gameObject.Equals(enemy)).First().DieWithExplotion();

    }
    public void KillBandit(GameObject enemy)
    {
        Bandits.Where(x => x.gameObject.Equals(enemy)).First().Die();
    }

    public void GameOver()
	{
        PanelController.ShowGameOverPanel();

        PlayerWeapon.enabled = false;
        OnGameOver.Invoke();
    }

    public void Exit()
    {
        Application.Quit();
    }

	public bool IsLeftBehinded(Vector2 ObjectPosition)
	{
		return PlayerPosition.position.y > ObjectPosition.y + 10;
    }
}
