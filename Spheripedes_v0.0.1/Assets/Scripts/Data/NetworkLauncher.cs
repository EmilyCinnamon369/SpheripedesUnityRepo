using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NetworkLauncher : MonoBehaviourPunCallbacks {
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private Button connectButton;

    [Header("Panels")]
    [SerializeField] private GameObject connectionPanel;
    [SerializeField] private GameObject builderPanel;

    [Header("Builder")]
    [SerializeField] private TemplateBuilderUI builder;

    [Header("Scenes")]
    [SerializeField] private string battleSceneName = "BattleScene";

    private const string ReadyKeyPrefix = "ready_";

    private void Start() {
        PhotonNetwork.AutomaticallySyncScene = true;
        connectButton.onClick.AddListener(OnConnectClicked);

        if (builder != null) {
            builder.OnTeamConfirmed += OnTeamConfirmed;
        } else {
            Debug.LogError("NetworkLauncher: builder reference is missing.");
        }

        ShowPanel(connectionPanel);
    }

    private void OnDestroy() {
        if (builder != null) {
            builder.OnTeamConfirmed -= OnTeamConfirmed;
        }
    }

    private void ShowPanel(GameObject panel) {
        if (connectionPanel != null) connectionPanel.SetActive(panel == connectionPanel);
        if (builderPanel != null) builderPanel.SetActive(panel == builderPanel);
    }

    private void OnConnectClicked() {
        connectButton.interactable = false;
        statusText.text = "Connecting...";
        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster() {
        statusText.text = "Connected. Joining room...";
        PhotonNetwork.JoinOrCreateRoom(
            "SpheripedesBattleRoom",
            new RoomOptions { MaxPlayers = 2 },
            TypedLobby.Default);
    }

    public override void OnJoinedRoom() {
        statusText.text = $"In room ({PhotonNetwork.CurrentRoom.PlayerCount}/2).";
        ShowPanel(builderPanel);
    }

    public override void OnPlayerEnteredRoom(Player newPlayer) {
        statusText.text = $"In room ({PhotonNetwork.CurrentRoom.PlayerCount}/2).";
    }

    private void OnTeamConfirmed(List<string> templateIds) {
        Debug.Log($"OnTeamConfirmed — local actor {PhotonNetwork.LocalPlayer.ActorNumber}, {templateIds.Count} templates.");

        // Store the local team for the battle scene handoff
        SpheripedeBattleHandoff.ConfirmedTeamIds = templateIds;

        // Mark this player ready via ROOM properties (not player properties).
        // Room properties are a single shared hashtable, so there's no per-player sync race.
        int actor = PhotonNetwork.LocalPlayer.ActorNumber;
        var props = new ExitGames.Client.Photon.Hashtable {
            { ReadyKeyPrefix + actor, true }
        };
        PhotonNetwork.CurrentRoom.SetCustomProperties(props);

        // Also check immediately in case we're the Master and the other player was already ready
        CheckAllReady();
    }

    public override void OnRoomPropertiesUpdate(ExitGames.Client.Photon.Hashtable changedProps) {
        CheckAllReady();
    }

    public override void OnPlayerLeftRoom(Player otherPlayer) {
        CheckAllReady();
    }

    private void CheckAllReady() {
        if (!PhotonNetwork.IsMasterClient) return;
        if (PhotonNetwork.CurrentRoom == null) return;
        if (PhotonNetwork.CurrentRoom.PlayerCount < 2) {
            Debug.Log("Waiting for second player...");
            return;
        }

        foreach (var player in PhotonNetwork.CurrentRoom.Players.Values) {
            string key = ReadyKeyPrefix + player.ActorNumber;
            bool ready = PhotonNetwork.CurrentRoom.CustomProperties.ContainsKey(key)
                      && (bool)PhotonNetwork.CurrentRoom.CustomProperties[key];

            Debug.Log($"  Actor {player.ActorNumber} ready: {ready}");

            if (!ready) {
                Debug.Log($"Actor {player.ActorNumber} not ready.");
                return;
            }
        }

        Debug.Log("All players ready. Loading battle scene.");
        PhotonNetwork.LoadLevel(battleSceneName);
    }
}

public static class SpheripedeBattleHandoff {
    public static List<string> ConfirmedTeamIds;
}