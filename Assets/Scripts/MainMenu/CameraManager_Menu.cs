using System.Collections;
using UnityEngine;
using Cinemachine;

public class CameraManager_Menu : MonoBehaviour
{
    private enum CameraType { NormalCamera, ClothesCamera }
    public static CameraManager_Menu Instance;

    [SerializeField] private CinemachineVirtualCamera[] allGameCameras;

    private void Awake()
    {
        Instance = this;
    }

    private CinemachineVirtualCamera ReturnCameraByType(CameraType type)
    {
        switch(type)
        {
            case CameraType.NormalCamera:
                return allGameCameras[0];
            case CameraType.ClothesCamera:
                return allGameCameras[1];
        }

        return null;
    }

    private void OnChangeCameraPriority(CameraType type)
    {
        for(int i = 0; i < allGameCameras.Length; ++i)
        {
            allGameCameras[i].Priority = 0;
        }

        ReturnCameraByType(type).Priority = 1;
    }

    public void OnNormalCamera()
    {
        OnChangeCameraPriority(CameraType.NormalCamera);
    }

    public void OnClothesCamera()
    {
        OnChangeCameraPriority(CameraType.ClothesCamera);
    }
}
