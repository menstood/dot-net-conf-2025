using UnityEngine;


public struct DetectionData
{
    public float x1, y1, x2, y2;
    public float conf;
    public int cls;
    public string label;
    public int trackId;
    public Vector2 center;
    public Vector2[] keypoints;

}
