using UnityEngine;
using Unity.Cinemachine;

public class CameraSwitch : MonoBehaviour
{
    public CinemachineVirtualCameraBase camera1third;
    public CinemachineVirtualCameraBase camera2first;

    public GameObject handGun;   // watergun in hard, showed in third person
    public GameObject fpsGun;    // watergun in first person, showed under MainCamera

    void Start()
    {
        camera1third.Priority.Value = 10;
        camera2first.Priority.Value = 0;
        handGun.SetActive(true);
        fpsGun.SetActive(false);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(1)) //right mouse button pressed, aim in first person
        {
            camera1third.Priority.Value = 0;
            camera2first.Priority.Value = 10;
            handGun.SetActive(false);
            fpsGun.SetActive(true);
        }
        if (Input.GetMouseButtonUp(1)) //right mouse button realsed, back to third person
        {
            camera1third.Priority.Value = 10;
            camera2first.Priority.Value = 0;
            handGun.SetActive(true);
            fpsGun.SetActive(false);
        }
    }
}
