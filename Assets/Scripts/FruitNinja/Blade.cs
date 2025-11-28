using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class Blade : MonoBehaviour
{
    public float sliceForce = 5f;
    public float minSliceVelocity = 0.01f;
    public WebcamFeedController webcamFeed;

    private Camera mainCamera;
    private Collider sliceCollider;
    private ParticleSystem sliceParticles;

    public Vector3 direction { get; private set; }
    public bool slicing { get; private set; }

    private Vector3 targetPosition;
    private bool hasTarget = false;

    private void Awake()
    {
        mainCamera = Camera.main;
        sliceCollider = GetComponent<Collider>();
        sliceParticles = GetComponentInChildren<ParticleSystem>();
    }

    private void Start()
    {
        // Start slicing immediately for wrist control
        StartSlice();
    }

    private void OnEnable()
    {
        StopSlice();
    }

    private void OnDisable()
    {
        StopSlice();
    }

    private void Update()
    {
        if (slicing && hasTarget) {
            ContinueSlice();
        }
    }

    public void OnDetect(List<DetectionData> detections)
    {
        if (detections == null || detections.Count == 0) return;

        // Get the most confident detection
        var detection = detections.OrderByDescending(d => d.conf).First();

        // Check for Right Wrist (Index 10)
        if (detection.keypoints != null && detection.keypoints.Length > 10)
        {
            Vector2 wristKpt = detection.keypoints[10];
            
            // Get dimensions from WebcamFeedController
            float width = 640;
            float height = 480;
            
            if (webcamFeed != null)
            {
                width = webcamFeed.targetWidth;
                height = webcamFeed.targetHeight;
            }

            targetPosition = ConvertToWorldPosition(wristKpt, width, height);
            hasTarget = true;
        }
    }

    private Vector3 ConvertToWorldPosition(Vector2 modelPos, float modelWidth, float modelHeight)
    {
        float scale = Screen.height / modelHeight;
        float displayWidth = modelWidth * scale;
        float offsetX = (Screen.width - displayWidth) / 2f;

        float screenX = offsetX + (modelPos.x * scale);
        float screenY = modelPos.y * scale; 

        // Z distance is important for ScreenToWorldPoint. 
        // We use the absolute Z position of the camera to project onto the Z=0 plane.
        float zDistance = Mathf.Abs(mainCamera.transform.position.z);
        Vector3 screenPoint = new Vector3(screenX, Screen.height - screenY, zDistance); 

        return mainCamera.ScreenToWorldPoint(screenPoint);
    }

    private void StartSlice()
    {
        // Initialize at current transform or zero
        Vector3 position = transform.position;
        position.z = 0f;
        transform.position = position;

        slicing = true;
        sliceCollider.enabled = true;
        sliceParticles.Play();
    }

    private void StopSlice()
    {
        slicing = false;
        sliceCollider.enabled = false;
        sliceParticles.Stop();
    }

    private void ContinueSlice()
    {
        Vector3 newPosition = targetPosition;
        newPosition.z = 0f;
        
        // Optional: Add Lerp here if movement is too jittery
        // newPosition = Vector3.Lerp(transform.position, newPosition, Time.deltaTime * 20f);

        direction = newPosition - transform.position;

        float velocity = direction.magnitude / Time.deltaTime;
        sliceCollider.enabled = velocity > minSliceVelocity;

        transform.position = newPosition;
    }

}
