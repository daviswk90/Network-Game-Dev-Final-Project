using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using Photon.Realtime;
using UnityEngine.Networking;
using System.Linq;
public class GameSceneManager : MonoBehaviourPunCallbacks
{
    // FIX #3: Initialized the list to prevent null reference errors.
    [SerializeField]
    List<string> messageList = new List<string>();
    private const string CurrentTurnKey = "CurrentPlayerTurn";
    public int currentTurn = -1;
    [SerializeField]
    TextMeshProUGUI messageText;
    public int teamJumpCount = 0;

    [SerializeField]
    private TextMeshProUGUI jumpCount_Text;
    private PhotonView _pv;

    public Dictionary<Player, bool> alivePlayerMap = new Dictionary<Player, bool>();
    public Dictionary <Player, bool> playersAtGoal = new Dictionary<Player, bool>();
    void Start()
    {
        _pv = this.gameObject.GetComponent<PhotonView>();

        if (PhotonNetwork.CurrentRoom == null)
        {
            SceneManager.LoadScene("LobbyScene");
            return;
        }
        else
        {
            //InitGame();
            StartCoroutine(DelayInit(2.5f));
        }
    }

    IEnumerator DelayInit(float sec)
    {
        yield return new WaitForSeconds(sec);
        InitGame();
    }

    public void InitGame()
    {
        InitTurn();
        foreach (var player in PhotonNetwork.CurrentRoom.Players.Values)
        {
            alivePlayerMap[player] = true;
            playersAtGoal[player] = false;
        }

        float spawnPointX = PhotonNetwork.LocalPlayer.ActorNumber == 1 ? -3f : 3f;
        float spawnPointY = 1f;
        PhotonNetwork.Instantiate("PhotonTempPlayer", new Vector3(spawnPointX, spawnPointY, 0), Quaternion.identity);
    }

    void InitTurn()
    {
        if (!PhotonNetwork.IsMasterClient)
            return;

        if (PhotonNetwork.CurrentRoom.CustomProperties.ContainsKey(CurrentTurnKey))
        {
            currentTurn = (int)PhotonNetwork.CurrentRoom.CustomProperties[CurrentTurnKey];
            return;
        }

        Player firstPlayer = PhotonNetwork.PlayerList[0];

        currentTurn = firstPlayer.ActorNumber;

        PhotonNetwork.CurrentRoom.SetCustomProperties(
            new ExitGames.Client.Photon.Hashtable
            {
            { CurrentTurnKey, currentTurn }
            });

        Debug.Log("Initial Turn: " + currentTurn);
    }
    public void SwitchTurn()
    {
        if (!PhotonNetwork.InRoom || PhotonNetwork.CurrentRoom == null)
            return;

        if (!PhotonNetwork.CurrentRoom.CustomProperties.ContainsKey(CurrentTurnKey))
            return;

        int currentTurnActorNumber =
            (int)PhotonNetwork.CurrentRoom.CustomProperties[CurrentTurnKey];

        foreach (Player player in PhotonNetwork.PlayerList)
        {
            if (player.ActorNumber != currentTurnActorNumber)
            {
                currentTurn = player.ActorNumber;

                PhotonNetwork.CurrentRoom.SetCustomProperties(
                    new ExitGames.Client.Photon.Hashtable
                    {
                    { CurrentTurnKey, currentTurn }
                    });

                Debug.Log("Turn switched to: " + currentTurn);
                break;
            }
        }
    }
    public void PlayerReachedGoal(Player player)
    {
        playersAtGoal[player] = true;
        if (playersAtGoal.Values.Count == 2 && playersAtGoal.Values.All(r => r))
        {
            Debug.Log("Both players have reached the goal!");
            CallRpcReloadGame();
        }
    }
    public override void OnRoomPropertiesUpdate(
    ExitGames.Client.Photon.Hashtable propertiesThatChanged)
    {
        base.OnRoomPropertiesUpdate(propertiesThatChanged);

        if (propertiesThatChanged.ContainsKey(CurrentTurnKey))
        {
            currentTurn =
                (int)PhotonNetwork.CurrentRoom.CustomProperties[CurrentTurnKey];

            Debug.Log("Turn Switched To: " + currentTurn);
        }
    }
    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        // FIX #5: Cleaned up the logic for when a player leaves.
        if (alivePlayerMap.ContainsKey(otherPlayer))
        {
            alivePlayerMap.Remove(otherPlayer);
        }

        if (PhotonNetwork.CurrentRoom.PlayerCount <= 1)
        {
            PhotonNetwork.LeaveRoom();
        }

        // The Master Client should check if the game is now over.
        if (PhotonNetwork.IsMasterClient)
        {
            CheckGameOver();
        }
    }

    public override void OnLeftRoom()
    {
        SceneManager.LoadScene("LobbyScene");
    }

    // This is called from the PlayerController when that player dies.
    public void CallRpcLocalPlayerDead()
    {
        _pv.RPC("RpcLocalPlayerDead", RpcTarget.All);
    }

    [PunRPC]
    void RpcLocalPlayerDead(PhotonMessageInfo info)
    {
        // Use info.Sender to safely identify which player sent this "I'm dead" message.
        if (alivePlayerMap.ContainsKey(info.Sender))
        {
            alivePlayerMap[info.Sender] = false;
        }

        // Only the Master Client decides if the game is over.
        if (PhotonNetwork.IsMasterClient)
        {
            CheckGameOver();
        }
    }

    bool CheckGameOver()
    {
        int playerCount = 0;
        foreach (bool player in playersAtGoal.Values)
        {
            if (player) playerCount++;
        }

        if (playerCount <= 0)
        {
            Debug.Log("Game Over! Loading next level for everyone.");
            // FIX #2: Use PhotonNetwork.LoadLevel to sync scene changes for ALL players.
            //PhotonNetwork.LoadLevel("GameScene2"); // Assuming you have a "GameScene2"
            CallRpcReloadGame();
            return true;
        }




        return false;
    }

    // --- Chat Message Functions ---
    public void CallRpcSendMessageToAll(string message)
    {
        _pv.RPC("RpcSendMessage", RpcTarget.All, message);
    }

    [PunRPC]
    void RpcSendMessage(string message, PhotonMessageInfo info)
    {
        if (messageList.Count >= 10)
        {
            messageList.RemoveAt(0);
        }

        // Add the sender's name to the message for clarity.
        messageList.Add($"[{info.Sender.NickName}]: {message}");
        UpdateMessage();
    }
    public void CallRPCPlayerReachedGoal(int actorNum)
    {
        _pv.RPC("RPCPlayerReachedGoal", RpcTarget.All, actorNum);
    }
    [PunRPC]
    void RPCPlayerReachedGoal(int actorNum)
    {
        Player player = PhotonNetwork.CurrentRoom.GetPlayer(actorNum);
        if (player != null)
        {
            playersAtGoal[player] = true;
            if (playersAtGoal.Values.Count == 2 && playersAtGoal.Values.All(r => r))
            {
                Debug.Log("Both players have reached the goal!");
                if (PhotonNetwork.IsMasterClient)
                {
                    CallRpcReloadGame();
                }
            }
        }
    }
    public void UpdateJumpCounter()
    {
        teamJumpCount++;
        jumpCount_Text.text = teamJumpCount.ToString();
    }
    void UpdateMessage()
    {
        if (messageText != null)
        {
            messageText.text = string.Join("\n", messageList);
        }
    }

    public void CallRpcSendMessageToMaster(string message)
    {
        _pv.RPC("RpcSendMessageToMaster", RpcTarget.MasterClient, message);
    }
    void CallRpcReloadGame()
    {
        _pv.RPC("ReloadGame", RpcTarget.All);

    }
    [PunRPC]
    void ReloadGame(PhotonMessageInfo info)
    {
        //SceneManager.LoadScene("GameScene");
        PhotonNetwork.LoadLevel("GameScene");
    }

    
}