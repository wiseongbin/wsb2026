using TMPro;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class MultipleImageTracker : MonoBehaviour
{
    [Header("AR Image Manager")]
    private ARTrackedImageManager imageManager;

    [Header("Prefabs")]
    public GameObject obj1;
    public GameObject obj2;

    [Header("Debug")]
    public TextMeshProUGUI debugText;

    private GameObject go1 = null;
    private GameObject go2 = null;

    [System.Obsolete]
    void Start()
    {
        imageManager = FindFirstObjectByType<ARTrackedImageManager>();

        if (imageManager == null)
        {
            Debug.LogError("ARTrackedImageManager를 찾을 수 없습니다.");
            return;
        }

        Debug.Log("ARTrackedImageManager 연결 완료");
    }

    void Update()
    {
        if (imageManager == null)
            return;

        foreach (var image in imageManager.trackables)
        {
            if (image.trackingState != TrackingState.Tracking)
                continue;

            string imageName = image.referenceImage.name;

            if (debugText != null)
                debugText.text = $"Tracked : {imageName}";

            // QR 이미지 인식
            if (imageName == "myQR")
            {
                if (go1 == null)
                {
                    go1 = Instantiate(
                        obj1,
                        image.transform.position,
                        image.transform.rotation
                    );
                }
                else
                {
                    go1.transform.SetPositionAndRotation(
                        image.transform.position,
                        image.transform.rotation
                    );
                }
            }

            // 명함 이미지 인식
            else if (imageName == "namecard")
            {
                if (go2 == null)
                {
                    go2 = Instantiate(
                        obj2,
                        image.transform.position,
                        image.transform.rotation
                    );
                }
                else
                {
                    go2.transform.SetPositionAndRotation(
                        image.transform.position,
                        image.transform.rotation
                    );
                }
            }
        }
    }

    private void OnDestroy()
    {
        if (go1 != null)
            Destroy(go1);

        if (go2 != null)
            Destroy(go2);
    }
}
