using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public static CameraScript Instance;
    private Transform player;
    private bool followPlayer = true;

    [SerializeField] float cameraOffset = 0;

    [SerializeField] private Transform xrOrigin;
    private bool isARMode = false;

    public Transform GetPlayer() => player;

    // SETTERS
    public void SetPlayer (Transform player) { this.player = player; }
    public void SetFollowPlayer(bool followPlayer) { this.followPlayer = followPlayer; }
    public void SetARMode(bool isAR) {  this.isARMode = isAR; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void LateUpdate()
    {
        if (!followPlayer || player == null) return;

        if(isARMode && xrOrigin != null)
        {
            xrOrigin.position = new Vector3(player.position.x + cameraOffset, xrOrigin.position.y, xrOrigin.position.z);
        }
        else
        {
            transform.position = new Vector3(player.position.x + cameraOffset, transform.position.y, transform.position.z);
        }
    }
}
