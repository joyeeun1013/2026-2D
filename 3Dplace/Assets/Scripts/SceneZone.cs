using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SceneZone : MonoBehaviour
{
    public GameObject prompt;        // PRESS E 글자
    public string sceneName;         // 넘어갈 씬 이름
    public int roomNumber;           // 나갈 때 기억할 현재 방 번호 (로비에서 들어갈 땐 0 그대로 두기!)
    public bool enterOnTouch = false; // 체크(✓)하면 닿자마자 바로 이동, 끄면 PRESS E 후 E키로 이동

    private bool playerNear;

    private void Start()
    {
        GetComponent<MeshRenderer>().enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (enterOnTouch)
        {
            MoveScene();
            return;
        }

        playerNear = true;
        if (prompt != null) prompt.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerNear = false;
        if (prompt != null) prompt.SetActive(false);
    }

    private void Update()
    {
        if (!enterOnTouch && playerNear && Keyboard.current.eKey.wasPressedThisFrame)
        {
            MoveScene();
        }
    }

    private void MoveScene()
    {
        if (roomNumber > 0) // 방에서 나갈 때만 내 방 번호 메모!
        {
            PortalData.lastRoomNumber = roomNumber;
        }
        SceneManager.LoadScene(sceneName);
    }
}