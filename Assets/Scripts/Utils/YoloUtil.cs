
using System;
using System.Collections.Generic;
using UnityEngine;

public static class YoloUtil
{
    public static void ProcessYoloPose(float[] tensorData, int detectionCount, ref List<DetectionData> detections, int numKeypoints = 17)
    {
        detections.Clear();
        int stride = 6 + numKeypoints * 3;
        for (int i = 0; i < detectionCount; i++)
        {
            int baseIdx = i * stride;
            float conf = tensorData[baseIdx + 4];
            if (conf < 0.7f)
                continue;

            int cls = (int)tensorData[baseIdx + 5];
            var detectionData = new DetectionData
            {
                x1 = tensorData[baseIdx + 0],
                y1 = tensorData[baseIdx + 1],
                x2 = tensorData[baseIdx + 2],
                y2 = tensorData[baseIdx + 3],
                conf = conf,
                cls = cls,
                label = ((YoloClassEnum)cls).ToString(),
                keypoints = new Vector2[numKeypoints],
            };

            int offset = baseIdx + 6;
            for (int k = 0; k < numKeypoints; k++)
            {
                float kx = tensorData[offset + k * 3 + 0];
                float ky = tensorData[offset + k * 3 + 1];
                detectionData.keypoints[k] = new Vector2(kx, ky);
            }

            detections.Add(detectionData);
        }
    }
    public static Rect GetFaceRoi(DetectionData data)
    {
        if (data.keypoints == null || data.keypoints.Length < 5)
        {
            float w = data.x2 - data.x1;
            float h = data.y2 - data.y1;
            float faceH = h * 0.25f;
            float faceW = faceH * 0.8f;
            float faceX = (data.x1 + data.x2) * 0.5f - faceW * 0.5f;
            float faceY = data.y2 - faceH;
            return new Rect(faceX, faceY, faceW, faceH);
        }

        Vector2 nose = data.keypoints[(int)PoseKeyPoint.Nose];
        Vector2 leftEye = data.keypoints[(int)PoseKeyPoint.LeftEye];
        Vector2 rightEye = data.keypoints[(int)PoseKeyPoint.RightEye];
        Vector2 leftEar = data.keypoints[(int)PoseKeyPoint.LeftEar];
        Vector2 rightEar = data.keypoints[(int)PoseKeyPoint.RightEar];

        Vector2 faceCenter = (nose + leftEye + rightEye) / 3f;

        float eyeDist = Vector2.Distance(leftEye, rightEye);
        if (eyeDist <= 1e-3f)
            eyeDist = Vector2.Distance(leftEar, rightEar) * 0.8f;

        float faceWidth = eyeDist * 2.5f;
        float faceHeight = eyeDist * 3.0f;

        faceCenter.y += faceHeight * 0.15f;

        return new Rect(
            faceCenter.x - faceWidth * 0.5f,
            faceCenter.y - faceHeight * 0.5f,
            faceWidth,
            faceHeight
        );
    }
}
