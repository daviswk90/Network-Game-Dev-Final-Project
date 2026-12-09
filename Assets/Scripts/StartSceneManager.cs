using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;

/// <summary>
/// Manages the initial scene interactions, specifically connecting to the Photon Master Server.
/// It inherits from MonoBehaviourPunCallbacks to get access to Photon's callback methods.
/// </summary>
public class StartSceneManager : MonoBehaviourPunCallbacks
{
    /// <summary>
    /// This public method is intended to be called by a UI Button's OnClick event.
    /// When called, it initiates the connection to the Photon server using the settings
    /// configured in the PhotonServerSettings file.
    /// </summary>
    public void OnClickStart()
    {
        // Connect to the Photon master server using the settings defined in the project.
        PhotonNetwork.AutomaticallySyncScene = true;
        PhotonNetwork.ConnectUsingSettings();
        // Log a message to the Unity console to confirm the method was called.
        print("ClickStart");
    }

    /// <summary>
    /// This is an override of a Photon callback method. It is automatically called
    /// by the Photon system once a successful connection to the Master Server is established.
    /// </summary>
    public override void OnConnectedToMaster()
    {
        // Log a message to the Unity console to confirm that the connection was successful.
        print("Connected!");
        SceneManager.LoadScene("LobbyScene");
    }
}