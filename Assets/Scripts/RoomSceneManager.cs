using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RoomSceneManager : MonoBehaviourPunCallbacks
{
    [SerializeField]
    private TextMeshProUGUI textRoomName;

    [SerializeField]
    private TextMeshProUGUI textPlayerList;

    [SerializeField]
    private Button buttonStartGame;

    [SerializeField]
    private Image panelToChangeColor;

    public string playerId; // Unique identifier for the player, can be used for various purposes like saving progress or identifying players in a database.
    void Start()
    {
        // If for some reason we are not in a room, go back to the lobby.
        if (PhotonNetwork.CurrentRoom == null)
        {
            SceneManager.LoadScene("LobbyScene");
            return; // THIS IS THE FIX. It stops the function here.
        }

        // If we are in a room, update the UI.
        textRoomName.text = "Room: " + PhotonNetwork.CurrentRoom.Name;
        UpdatePlayerList();
    }

    // This is called by Photon every time a player enters or leaves,
    // or when the Master Client changes.
    private void UpdatePlayerList()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Players:");

        // Loop through all players in the room and display their nickname.
        foreach (var player in PhotonNetwork.CurrentRoom.Players.Values)
        {
            sb.AppendLine("- " + player.NickName);
        }
        textPlayerList.text = sb.ToString();

        // Only the player who is the "Master Client" can start the game.
        if (buttonStartGame != null)
        {
            buttonStartGame.interactable = PhotonNetwork.IsMasterClient;
        }
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        UpdatePlayerList();
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        UpdatePlayerList();
    }
    
    public override void OnMasterClientSwitched(Player newMasterClient)
    {
        UpdatePlayerList();
    }

    // This is called by the "Start Game" button's OnClick event.
    public void OnClickStartGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    // This is called by the "Leave Room" button's OnClick event.
    public void OnClickLeaveRoom()
    {
        PhotonNetwork.LeaveRoom();
    }

    // This is automatically called by Photon after LeaveRoom() completes.
    public override void OnLeftRoom()
    {
        SceneManager.LoadScene("LobbyScene");
    }

    public void ChangePanelColor()
    {
        if (panelToChangeColor != null)
        {
            panelToChangeColor.color = Color.green;
        }
    }

    public void CreatePlayerId()
    {
        // Create a unique player ID based on the current time and a random number.
        playerId = "Player_" + System.DateTime.Now.Ticks + "_" + Random.Range(100, 999);
        PhotonNetwork.LocalPlayer.NickName = playerId;
    }
    public override void OnDisconnected(DisconnectCause cause)
    {
        Debug.Log($"{playerId} disconnected: " + PhotonNetwork.LocalPlayer.NickName + ", Cause: " + cause);
        SceneManager.LoadScene("LobbyScene");
        StartCoroutine(ReconnectLoop());
    }
    public IEnumerator ReconnectLoop()
    {
        while (PhotonNetwork.NetworkingClient.LoadBalancingPeer.PeerState != PeerStateValue.Disconnected)
        {
            yield return new WaitForSeconds(0.2f);
        }
        while (!PhotonNetwork.IsConnected)
        {
            Debug.Log("Attempting to reconnect...");
            if (PhotonNetwork.ReconnectAndRejoin())
            {
                Debug.Log("Reconnected successfully!");
                break;
            }
            else
            {
                Debug.Log("Reconnect failed, retrying in 5 seconds...");
                System.Threading.Thread.Sleep(5000); // Wait for 5 seconds before retrying
                PhotonNetwork.Reconnect();
            }
        }
    }
}