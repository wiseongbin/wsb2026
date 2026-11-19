using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class DrawLines : MonoBehaviour
{
    public LineSettings lineSetting;
    public Camera arCam;

    Dictionary<int, ARLine> lines = new Dictionary<int, ARLine>();

    private bool canDraw = false;
    bool initialized = false;
    bool isStarting = false;
    int lineCount = -1;

    void Awake()
    {
        // AR 카메라 가져오기
        if (arCam == null)
        {
            arCam = Camera.main;
        }

        // ARLine 초기화
        lines = new Dictionary<int, ARLine>();

        canDraw = false;
        initialized = true;

        isStarting = false;
        lineCount = -1;
    }

    void Update()
    {
        if (canDraw)
        {
            DrawLine();
        }
    }

    public void StartDrawing()
    {
        canDraw = true;
        isStarting = true;
    }

    // 그리기 종료
    public void StopDrawing()
    {
        canDraw = false;
        isStarting = true;
    }

    void DrawLine()
    {
        if (!canDraw) return;

        Vector3 drawPosition = arCam.ScreenToWorldPoint(
            new Vector3(Screen.width / 2, Screen.height / 2, 0.2f)
        );

        if (isStarting)
        {
            isStarting = false;

            ARLine line = new ARLine(lineSetting);

            lineCount++;

            lines.Add(lineCount, line);

            line.AddNewLineRenderer(transform, drawPosition);
        }
        else
        {
            lines[lineCount].AddPoint(drawPosition);
        }
    }

    Vector3 GetMouseWorldPosition()
    {
        Vector3 mousePosition = Input.mousePosition;
        mousePosition.z = 10f;

        return Camera.main.ScreenToWorldPoint(mousePosition);
    }
}