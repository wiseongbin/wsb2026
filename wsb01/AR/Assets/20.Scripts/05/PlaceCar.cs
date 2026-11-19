using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class PlaceCar : MonoBehaviour
{
    public GameObject marker;

    private ARRaycastManager arRayManager;

    private List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Start()
    {
        arRayManager = GetComponent<ARRaycastManager>();

        marker.SetActive(false);
    }

    void Update()
    {
        DetectGround();
    }

    void DetectGround()
    {
        // 화면 중앙 좌표
        Vector2 screenCenter = new Vector2(
            Screen.width / 2,
            Screen.height / 2
        );

        // Plane 감지
        if (arRayManager.Raycast(
            screenCenter,
            hits,
            TrackableType.PlaneWithinPolygon))
        {

            Pose hitPose = hits[0].pose;

            marker.SetActive(true);
            marker.transform.position = hitPose.position;
            marker.transform.rotation = hitPose.rotation;
        }
        else
        {
            marker.SetActive(false);
        }
    }
}