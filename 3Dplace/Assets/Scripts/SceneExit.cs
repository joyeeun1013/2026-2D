using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneExit : MonoBehaviour
{
    public int currentRoomNumber; // 내가 지금 몇 번 방인지 적는 칸

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.name == "Door_12_Black 1" || collision.gameObject.name == "Door_2_Black" || collision.gameObject.name == "Door_4_Black" || collision.gameObject.name == "Door")
        {
            PortalData.lastRoomNumber = currentRoomNumber; // 나가기 전에 내 방 번호 메모!
            SceneManager.LoadScene("lobby");
        }
    }
}