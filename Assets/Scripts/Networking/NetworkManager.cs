using EpipeCore;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Purchasing.MiniJSON;

namespace STNS.Networking
{
    public class NetworkManager : EpipeMessenger
    {
        public UnityEvent OnDataUpdate;

        public PlayerData playerData;

        public GameData ClientData
        {
            get
            {
                return _clientdata;
            }
            private set
            {
                GameData olddata = _clientdata;

                _clientdata = value;

                if (value != olddata)
                    OnDataUpdate?.Invoke();
            }
        }

        GameData _clientdata = new GameData();

        protected override void Start()
        {
            base.Start();

            playerData = new PlayerData();

            playerData.MacAddress = GetMacAddress();
            playerData.CurrentScore = (uint)ClassicMode.instance.Score;
            playerData.LastScore = (uint)SaveAndLoad.LastRecord;
            playerData.HighestScore = (uint)SaveAndLoad.TopRecord;
        }
        private void OnApplicationQuit()
        {
            DisconnectFromServer();
        }

        public void GetUpdateFromServer()
        {
            if (!ConnectionStatus)
            {
                Debug.LogWarning("Unable to connect to server to update client data.");

                return;
            }

            GetUpdateAsync();

            //Task task = new Task(() =>
            //{
            //    Debug.Log("start updating game And server.");
            //    GameData data = GetGameData();
            //    Debug.Log($"Data recived. Online Players:{data.OnlinePlayers.Count}");

            //    if (playerData.LastPlayTime.Ticks == 0)
            //        playerData.LastPlayTime = DateTime.UtcNow;

            //    playerData.CurrentScore = (uint)ClassicMode.instance.Score;
            //    data.LastAccessPlayer = playerData;

            //    data.RigesterOrUpdateplayer(playerData);

            //    SendGameData(data);

            //    ClientData = data;

            //});

            //task.Start();
        }
        public void DisconnectFromServer()
        {
            if (!ConnectionStatus)
            {
                Debug.LogWarning("Unable to connect to server to update client data.");

                return;
            }

            Debug.Log("start updating game And server.");
            GameData data = GetGameData();
            Debug.Log($"Data recived. Online Players:{data.OnlinePlayers.Count}");

            playerData.CurrentScore = (uint)ClassicMode.instance.Score;
            data.LastAccessPlayer = playerData;

            data.MakePlayerOffline(playerData);

            SendGameData(data);
        }
        public GameData GetGameData()
        {
            GameData data = new GameData();

            try
            {
                var Messages = GetMessages();

                if (Messages.Count == 0)
                    return data;

                data = JsonConvert.DeserializeObject<GameData>(Messages.First().MessagePart.GetBodyAsText());
            }
            catch (Exception e)
            {
                Debug.LogError("Failed to get new messages. " +e.Message );
            }

            return data;
        }
        public void SendGameData(GameData data)
        {
            Debug.Log("Serializing data.");

            string serilizeddata = JsonConvert.SerializeObject(data, Formatting.Indented);

            SendMessageEpipe(serilizeddata, playerData.MacAddress+"_PLAYERDATA","24stnsPlayers");
            Debug.Log("Data sent.");
        }

        async void GetUpdateAsync()
        {
            try
            {

                // فقط کارهای خالص سیستمی را در پس‌زمینه انجام بده
                Debug.Log("start updating game And server.");

                GameData data = await Task.Run(() =>
                {
                    return GetGameData();
                });

                Debug.Log($"Data recived. Online Players:{data.OnlinePlayers.Count}");

                if (playerData.LastPlayTime.Ticks == 0)
                    playerData.LastPlayTime = DateTime.UtcNow;

                playerData.CurrentScore = (uint)ClassicMode.instance.Score;
                data.LastAccessPlayer = playerData;

                data.RigesterOrUpdateplayer(playerData);

                await Task.Run(() =>
                {
                    SendGameData(data);
                });

                ClientData = data;

            }
            catch (Exception ex)
            {
                Debug.LogError($"Error in GetUpdateFromServer: {ex.Message}");
            }
        }

        public void OnTaskSuccess()
        {
            Debug.Log("UnityEvent invoked successfully! Task completed.");
        }
        string GetMacAddress()
        {
            //return
            //    (
            //        from nic in NetworkInterface.GetAllNetworkInterfaces()
            //        where nic.OperationalStatus == OperationalStatus.Up
            //        select nic.GetPhysicalAddress().ToString()
            //    ).FirstOrDefault();

            return HeadName;
        }
    }

    [Serializable]
    public class GameData
    {
        public Dictionary<string,PlayerData> AllData;
        public Dictionary<string, PlayerData> OnlinePlayers;
        public PlayerData LastAccessPlayer;

        public GameData() 
        {
            AllData = new Dictionary<string,PlayerData>();
            OnlinePlayers = new Dictionary<string,PlayerData>();
        }

        public bool IsPlayerExist(PlayerData playerdata)
        {
            return AllData.Where(x => string.Equals(x.Key, playerdata.MacAddress)).Count() != 0;
        }
        public bool IsPlayerOnline(PlayerData playerdata)
        {
            return OnlinePlayers.Where(x => string.Equals(x.Key, playerdata.MacAddress)).Count() != 0;
        }

        public void RigesterOrUpdateplayer(PlayerData playerData)
        {
            if (!IsPlayerExist(playerData))
            {
                AllData.Add(playerData.MacAddress, playerData);

                goto Final;
            }

            AllData[playerData.MacAddress] = playerData;

            Final:
            if (!IsPlayerOnline(playerData))
            {
                OnlinePlayers.Add(playerData.MacAddress, playerData);
                return;
            }

            OnlinePlayers[playerData.MacAddress] = playerData;
        }

        public void MakePlayerOffline(PlayerData playerData)
        {
            if (!IsPlayerExist(playerData))
            {
                AllData.Add(playerData.MacAddress, playerData);

                goto Final;
            }

            AllData[playerData.MacAddress] = playerData;

        Final:
            if (IsPlayerOnline(playerData))
                OnlinePlayers.Remove(playerData.MacAddress);
        }

    }

    [Serializable]
    public struct PlayerData
    {
        public string MacAddress;
        public DateTime LastPlayTime;
        public uint CurrentScore;
        public uint LastScore;
        public uint HighestScore;
    }
}
