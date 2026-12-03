using UnityEngine;

public class LobbySpawnManager : MonoBehaviour
{
    public Transform player;       // 로비의 플레이어(Capsule)
    public Transform[] spawnPoints; // 1~4번 문 앞 위치들

    void Start()
    {
        int roomNum = PortalData.lastRoomNumber;

        // 1~4번 방에서 나왔을 때만 해당 문 앞으로 이동
        if (roomNum >= 1 && roomNum <= spawnPoints.Length)
        {
            // CharacterController가 있다면 위치 이동 전 잠시 꺼줘야 순간이동이 먹힘
            CharacterController cc = player.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            player.position = spawnPoints[roomNum - 1].position;
            player.rotation = spawnPoints[roomNum - 1].rotation;

            if (cc != null) cc.enabled = true;
        }
    }
}