using UnityEngine;

public class CameraController : MonoBehaviour
{
    //[SerializeField] float camera_distance = 10f;
    //Vector3 target_pos;
    //Transform follow_target;
    //Vector3 cam_pos;
    //float cam_pos_mod = 0.1f;
    //float cam_pos_delay = 0.2f;
    float zoomCurrent = 5f;
    float zoomTarget = 5f;
    [SerializeField] float zoomMin;
    [SerializeField] float zoomMax;
    [SerializeField] float zoomT;
    [SerializeField] float slimeSpeedZoomStart;
    [SerializeField] float slimeSpeedZoomFinish;

    [SerializeField] Camera cam;



    void LateUpdate()
    {
        if (GameManager.instance.PlayerInstance)
        {
            //    var player = GameManager.instance.PlayerInstance;
            //    target_pos = player.transform.position;
            //    MoveCamera();
            CalculateZoom();
        }

    }

    void CalculateZoom()
    {
        float magnitude = GameManager.instance.PlayerInstance.Move.magnitude;

        if (magnitude < slimeSpeedZoomStart)
        {
            zoomTarget = zoomMin;
        }
        else if (magnitude > slimeSpeedZoomFinish)
        {
            zoomTarget = zoomMax;
        }
        else
        {
            zoomTarget = zoomMin + (magnitude - slimeSpeedZoomStart) / (slimeSpeedZoomFinish - slimeSpeedZoomStart) * (zoomMax - zoomMin);
        }

        zoomCurrent = Mathf.Lerp(zoomCurrent, zoomTarget, zoomT);
        cam.orthographicSize = zoomCurrent;
    }

    //void MoveCamera()
    //{
    //    cam_pos = transform.position;
    //    cam_pos = Vector2.Lerp(cam_pos, target_pos, cam_pos_mod);
    //    cam_pos = new Vector3(cam_pos.x, cam_pos.y, -camera_distance);
    //    transform.position = cam_pos;
    //}
}
