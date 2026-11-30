using UnityEngine;

public class AROriginFollow : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform arCam;
    [SerializeField] private float camOffset = 0f;

    private bool followPlayer = true;

    public void SetPlayer(Transform player) { this.player = player; }
    public void SetFollowPlayer(bool followPlayer) { this.followPlayer = followPlayer; }

    void LateUpdate()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        if (!followPlayer || player == null || arCam == null) return;

        float targetCamX = player.position.x + camOffset;
        float offsetX = targetCamX - arCam.localPosition.x;

        transform.position = new Vector3(offsetX, transform.position.y, transform.position.z);
    }
}
