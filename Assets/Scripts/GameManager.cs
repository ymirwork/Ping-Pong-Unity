using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using PurrNet;
using PurrNet.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : NetworkBehaviour
{
    [Header(" Elements ")]
    [SerializeField] private Ball ballPrefab;
    private Ball _currentBall;
    
    [SerializeField] private float ballSpeed = 5;
    [SerializeField] private bool DEBUG = false;
    

    [Header(" UI ")]
    [SerializeField] private TMP_Text player1Score;
    [SerializeField] private TMP_Text player2Score;
    public SyncVar<int> player1Value = new SyncVar<int>();
    public SyncVar<int> player2Value = new SyncVar<int>();

        
    protected override void OnSpawned()
    {
        base.OnSpawned();

        if (!isServer) return;
        
        InstanceHandler.RegisterInstance(this);

        SpawnBallAsync().Forget();
        

    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        InstanceHandler.UnregisterInstance<GameManager>();
    }

    private async UniTask SpawnBallAsync()
    {
        if (DEBUG) 
            SpawnBallServerRPC();
        
        if (networkManager.players.Count < 1) 
        { 
            Debug.Log($"Waiting for players to join..."); 
            await UniTask.WaitUntil(() => networkManager.players.Count == 2);
        }

        await UniTask.Delay(TimeSpan.FromSeconds(3));

        SpawnBallServerRPC();
        
    }

    [ServerRpc(requireOwnership: false)]
    public void SpawnBallServerRPC()
    {
        if (_currentBall)
            Destroy(_currentBall.gameObject);
        
        _currentBall = Instantiate(ballPrefab, transform.position, Quaternion.identity);
        var randomDir = GetRandomDirection();
        _currentBall.Configure(randomDir, ballSpeed);
    }
    
    //[ServerRpc(requireOwnership: false)]
    public void UpdateScore(int playerNumber)
    {
        switch (playerNumber)
        {
            //TODO POINTS DONT SYNC
            //TODO RESET GAME AFTER X SCORE
            case 1:
                //LEFT PLAYER
                player1Value.value++;
                player1Score.text = player1Value.value.ToString();
                break;
            case 2:
                player2Value.value++;
                player2Score.text = player2Value.value.ToString();
                break;
        }
    }
    
    private Vector2 GetRandomDirection()
    {
        float minAngle1 = 120f;
        float maxAngle1 = 240f;
        float minAngle2 = 60f;
        float maxAngle2 = 300f;
        
        return new Vector2(
            UnityEngine.Random.Range(0, 2) == 0
                ? Mathf.Cos(UnityEngine.Random.Range(minAngle1, maxAngle1) * Mathf.Deg2Rad)
                : Mathf.Cos(UnityEngine.Random.Range(minAngle2, maxAngle2) * Mathf.Deg2Rad),
            UnityEngine.Random.Range(0, 2) == 0
                ? Mathf.Sin(UnityEngine.Random.Range(minAngle1, maxAngle1) * Mathf.Deg2Rad)
                : Mathf.Sin(UnityEngine.Random.Range(minAngle2, maxAngle2) * Mathf.Deg2Rad)
        ).normalized;

    }
    
}
