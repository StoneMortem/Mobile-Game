using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ARSwitcher : MonoBehaviour
{

    [SerializeField] private ARSession arSession;
    [SerializeField] private ARCameraBackground arCamBG;

    [SerializeField] private GameObject gameplayBG;

    public void SetBackground(bool toggleAR)
    {
        arSession.enabled = toggleAR;
        arCamBG.enabled = toggleAR;

        gameplayBG.SetActive(!toggleAR);
    }
}
