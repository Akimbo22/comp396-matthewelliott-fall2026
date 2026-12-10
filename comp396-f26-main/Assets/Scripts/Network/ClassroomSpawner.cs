using Fusion;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ClassroomSpawner : SimulationBehaviour, IPlayerJoined
{
    public GameObject playerPrefab;
    public Vector3 spawnAreaCenter = new Vector3(0, 1, 0);

    async void Start()
    {
        var runner = GetComponent<NetworkRunner>();
        await runner.StartGame(new StartGameArgs()
        {
            GameMode = GameMode.Shared,
            SessionName = "OnlineClassroom",
            Scene = SceneRef.FromIndex(SceneManager.GetActiveScene().buildIndex),
            SceneManager = GetComponent<NetworkSceneManagerDefault>()
        });
    }

    public void PlayerJoined(PlayerRef player)
    {
        if(player == Runner.LocalPlayer)
        {
            Vector3 randomOffset = new Vector3(UnityEngine.Random.Range(-4f, 4f), 0, UnityEngine.Random.Range(-4f, 4f));
            Runner.Spawn(playerPrefab, spawnAreaCenter + randomOffset, Quaternion.identity, player);
        }
    }

}
