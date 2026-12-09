using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Photon.Realtime;
using System.Text;
using TMPro;


public class LobbySceneManager : MonoBehaviourPunCallbacks
{
    [SerializeField]
    private TMP_InputField inputRoomName;

    [SerializeField]
    private TMP_InputField inputPlayerName;



    [SerializeField]
    private TextMeshProUGUI textRoomList;


    void Start()
    {
        if (PhotonNetwork.IsConnected == false)
        {
            SceneManager.LoadScene("StartScene");
        }
        else
        {   if (PhotonNetwork.CurrentLobby == null)
            {
                PhotonNetwork.JoinLobby();
            }
        }
           
        }
    
    public override void OnConnectedToMaster()
    {
        print("Connected to Master!");
        Debug.Log("Region: " + PhotonNetwork.PhotonServerSettings.AppSettings.CloudRegion);
        Debug.Log("Game Version: " + PhotonNetwork.GameVersion);
        Debug.Log("Server: " + PhotonNetwork.Server);
        PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        print("Lobby joined.");
    }

    public string GetRoomName()
    {
        string roomName = inputRoomName.text;
        return roomName.Trim();
    }

    public string GetPlayerName()
    {
        string playerName = inputPlayerName.text;
        return playerName.Trim();
    }




    public void OnClickCreateRoom()
{
    string playerName = GetPlayerName(); // A helper function to get name from input field
    if (string.IsNullOrEmpty(playerName))
    {
        Debug.LogError("Player Name is invalid.");
        return;
    }
    if (!PhotonNetwork.IsConnectedAndReady)
        {
            Debug.LogError("Not connected to Photon server.");
            return;
        }

        // Set the NickName *before* creating the room
        PhotonNetwork.LocalPlayer.NickName = playerName;

    string roomName = GetRoomName(); // A helper function to get room name
    if (!string.IsNullOrEmpty(roomName))
    {
        PhotonNetwork.CreateRoom(roomName);
    }
}

public void OnClickJoinRoom()
{
    string playerName = GetPlayerName(); // A helper function to get name from input field
    if (string.IsNullOrEmpty(playerName))
    {
        Debug.LogError("Player Name is invalid.");
        return;
    }

    // Set the NickName *before* joining the room
    PhotonNetwork.LocalPlayer.NickName = playerName;
        string roomName = GetRoomName(); // A helper function to get room name
        
        if (!PhotonNetwork.IsConnectedAndReady)
        {
            Debug.LogError("Not connected to Photon server.");
            return;
        }
        
        if (!string.IsNullOrEmpty(roomName))
        {
            PhotonNetwork.JoinRoom(roomName);
        }
        if (string.IsNullOrEmpty(roomName))
        {
            Debug.LogError("Room Name is invalid.");
            return;
        }


    }
    public override void OnCreatedRoom()
    {
        Debug.Log("Room created successfully: " + PhotonNetwork.CurrentRoom.Name);
    }
    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        Debug.LogError("Failed to create room. Code: " + returnCode + " Message: " + message);
    }

    public override void OnJoinedRoom()
    {
        print("Room Joined!");
        Debug.Log("Successfully joined room: " + PhotonNetwork.CurrentRoom.Name);
        SceneManager.LoadScene("RoomScene");
    }
    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        Debug.LogError("Failed to join room. Code: " + returnCode + " Message: " + message);
    }

    private Dictionary<string, RoomInfo> cachedRoomList = new Dictionary<string, RoomInfo>();

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        foreach (RoomInfo roomInfo in roomList)
        {
            if (roomInfo.RemovedFromList)
            {
                cachedRoomList.Remove(roomInfo.Name);
            }
            else
            {
                cachedRoomList[roomInfo.Name] = roomInfo;
            }
        }
        StringBuilder sb = new StringBuilder();

        foreach (RoomInfo roomInfo in cachedRoomList.Values)
        {
            if (roomInfo.PlayerCount > 0)
            {
                sb.AppendLine(
                    $"Room: {roomInfo.Name} | Players: {roomInfo.PlayerCount}"
                );
            }
        }

        textRoomList.text = sb.ToString();

        if (cachedRoomList.Count == 0)
        {
            textRoomList.text = "No rooms available.";
        }
    }
}