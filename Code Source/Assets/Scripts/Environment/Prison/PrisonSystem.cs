using System;
using System.Collections.Generic;
using UnityEngine;

public class PrisonSystem : MonoBehaviour
{
    public static PrisonSystem Instance { get; private set; }

    [Header("Prison Settings")]
    public Transform prisonSpawnPoint;

    private HashSet<GameObject> _prisonedPlayers = new();

    public event Action<GameObject> OnPlayerCaptured;
    public event Action OnAllPlayersCaptured;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private int GetTotalPlayerCount()
    {
        return PlayerManager.Instance != null ? PlayerManager.Instance.PlayerCount : 0;
    }

    public void CapturePlayer(GameObject player)
    {
        if (_prisonedPlayers.Contains(player)) return;

        _prisonedPlayers.Add(player);

        if (prisonSpawnPoint != null)
        {
            CharacterController cc = player.GetComponent<CharacterController>();
            if (cc != null)
            {
                cc.enabled = false;
                player.transform.position = prisonSpawnPoint.position;
                cc.enabled = true;
            }
            else
            {
                player.transform.position = prisonSpawnPoint.position;
            }
        }

        OnPlayerCaptured?.Invoke(player);

        int totalPlayers = GetTotalPlayerCount();
        if (_prisonedPlayers.Count >= totalPlayers && totalPlayers > 0)
        {
            OnAllPlayersCaptured?.Invoke();
            GameManager.Instance?.LoseGame();
        }
    }

    public void ReleasePlayer(GameObject player)
    {
        _prisonedPlayers.Remove(player);
    }

    public void ReleaseAllPlayers()
    {
        _prisonedPlayers.Clear();
    }

    public bool IsPlayerInPrison(GameObject player)
    {
        return _prisonedPlayers.Contains(player);
    }

    public int GetPrisonedPlayerCount()
    {
        return _prisonedPlayers.Count;
    }
}
