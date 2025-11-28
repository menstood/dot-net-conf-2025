using System;
using System.Collections.Generic;
using UnityEngine;

public class GUIAnnotate : MonoBehaviour
{

    private float width = 640;
    private float height = 480;
    public Color annotateColor;

    private List<DetectionData> detections;
    private GUIStyle style;
    private static readonly (int a, int b)[] skeletonPairs =
   {
        (5, 7), (7, 9), (6, 8), (8, 10),
        (11, 13), (13, 15), (12, 14), (14, 16),
        (5, 6), (11, 12), (5, 11), (6, 12)
    };

    void Start()
    {
        style = new GUIStyle();
        style.normal.textColor = annotateColor;
        style.fontSize = 32;

    }

    public void Init(Texture webcamTexture, ref List<DetectionData> detectionData)
    {
        width = webcamTexture.width;
        height = webcamTexture.height;
        detections = detectionData;
    }

    void Update()
    {

    }

    void OnGUI()
    {
        if (detections == null) return;

        float inputW = width;   // 640
        float inputH = height;  // 480

        float screenW = Screen.width;   // 1080
        float screenH = Screen.height;  // 1920

        float scale = screenH / inputH;
        float displayW = inputW * scale;

        float offsetX = (screenW - displayW) / 2f;

        foreach (var d in detections)
        {
            if (d.conf < 0.5f) continue;

            float x1 = offsetX + d.x1 * scale;
            float y1 = d.y1 * scale;
            float x2 = offsetX + d.x2 * scale;
            float y2 = d.y2 * scale;

            Rect rect = new Rect(x1, y1, x2 - x1, y2 - y1);

                DrawRect(rect, 2f, annotateColor);
                GUI.Label(new Rect(rect.x, rect.y - 22, 320, 22),
                    $"ID {d.trackId} Dir {d.label} {d.conf:F2}", style);

            if ( d.keypoints != null)
            {

                DrawPose(d.keypoints, scale, offsetX);
                Rect faceRoi = YoloUtil.GetFaceRoi(d);
                Rect scaledFaceRoi = new Rect(
                    offsetX + faceRoi.x * scale,
                    faceRoi.y * scale,
                    faceRoi.width * scale,
                    faceRoi.height * scale);
                DrawRect(scaledFaceRoi, 2f, Color.yellow);
            }
        }
    }

    private void DrawPose(Vector2[] kpts, float scale, float offsetX)
    {
        GUI.color = annotateColor;
        for (int i = 0; i < kpts.Length; i++)
        {
            Vector2 pt = new Vector2(offsetX + kpts[i].x * scale, kpts[i].y * scale);
            GUI.DrawTexture(new Rect(pt.x - 2, pt.y - 2, 4, 4), Texture2D.whiteTexture);
        }

        foreach (var (a, b) in skeletonPairs)
        {
            if (a < kpts.Length && b < kpts.Length)
            {
                Vector2 pa = new Vector2(offsetX + kpts[a].x * scale, kpts[a].y * scale);
                Vector2 pb = new Vector2(offsetX + kpts[b].x * scale, kpts[b].y * scale);
                DrawLine(pa, pb, 2f, annotateColor);
            }
        }
    }

    private void DrawRect(Rect rect, float thickness, Color color)
    {
        Color old = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, thickness), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(rect.x, rect.y + rect.height - thickness, rect.width, thickness), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(rect.x, rect.y, thickness, rect.height), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(rect.x + rect.width - thickness, rect.y, thickness, rect.height), Texture2D.whiteTexture);
        GUI.color = old;
    }

    private void DrawLine(Vector2 p1, Vector2 p2, float thickness, Color color)
    {
        Matrix4x4 m = GUI.matrix;
        Color old = GUI.color;
        GUI.color = color;

        float angle = Mathf.Atan2(p2.y - p1.y, p2.x - p1.x) * Mathf.Rad2Deg;
        float length = Vector2.Distance(p1, p2);
        GUIUtility.RotateAroundPivot(angle, p1);
        GUI.DrawTexture(new Rect(p1.x, p1.y - thickness / 2, length, thickness), Texture2D.whiteTexture);
        GUI.matrix = m;
        GUI.color = old;
    }
}
