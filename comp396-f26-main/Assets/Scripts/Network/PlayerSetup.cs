using Fusion;
using StarterAssets;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSetup : NetworkBehaviour
{
    public GameObject playerCameraRoot;
    public GameObject cinemachineCamera;

    public override void Spawned()
    {
        if(!Object.HasStateAuthority)
        {
            GetComponent<CharacterController>().enabled = false;
            GetComponent<PlayerInput>().enabled = false;
            GetComponent<StarterAssetsInputs>().enabled = false;

            if (TryGetComponent<ThirdPersonController>(out var tpc)) tpc.enabled = false;

            if(playerCameraRoot != null) playerCameraRoot.SetActive(false);
            if (cinemachineCamera != null) cinemachineCamera.SetActive(false);


        }
        else
        {
            var vcam = FindAnyObjectByType<CinemachineCamera>();
            if(vcam != null )
            {
                vcam.Follow = playerCameraRoot.transform;
            }
        }
    }
}
