using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ARSwitcher : MonoBehaviour
{

    [SerializeField] private ARSession arSession;
    [SerializeField] private ARCameraBackground arCamBG;

    [SerializeField] private GameObject gameplayBG;
    [SerializeField] private Transform arCamTransform;

    private Vector3 default2DCamLocalPos;
    private Quaternion default2DCamLocalRot;

    [SerializeField] private AROriginFollow arOriginFollow;

    void Start()
    {
        if(arCamTransform != null)
        {
            default2DCamLocalPos = arCamTransform.localPosition;
            default2DCamLocalRot = arCamTransform.localRotation;
        }
    }

    public void SetBackground(bool toggleAR)
    {
        arSession.enabled = toggleAR;
        arCamBG.enabled = toggleAR;

        gameplayBG.SetActive(!toggleAR);

        if(CameraScript.Instance != null)
        {
            CameraScript.Instance.SetARMode(toggleAR);
        }

        if(!toggleAR && arCamTransform != null)
        {
            arCamTransform.localPosition = default2DCamLocalPos;
            arCamTransform.localRotation = default2DCamLocalRot;
        }

        if(arOriginFollow != null && CameraScript.Instance != null)
        {
            arOriginFollow.SetPlayer(CameraScript.Instance.GetPlayer());
        }
    }
}
