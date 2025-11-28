using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class WebcamFeedController : MonoBehaviour
{
    public RawImage rawImage;
    public int targetWidth = 1280;
    public int targetHeight = 800;

    public UnityEvent<Texture> OnWebcamFrameReceived;

    WebCamTexture webcam;
    RenderTexture resizedTexture;
    bool started;
    bool sentframe;

    void Start()
    {
        StartWebcam();
    }

    void StartWebcam()
    {
        if (started) return;

        var devices = WebCamTexture.devices;
        if (devices.Length == 0) return;

        webcam = new WebCamTexture(devices[0].name, 1280, 720, 30);
        resizedTexture = new RenderTexture(targetWidth, targetHeight, 0);
        rawImage.texture = resizedTexture;
        
        webcam.Play();
        
    
        started = true;
    }

    void Update()
    {
        if (!started || webcam == null) return;

        // Blit webcam to resized texture
        Graphics.Blit(webcam, resizedTexture);

        rawImage.rectTransform.localScale = new Vector3(
            webcam.videoVerticallyMirrored ? -1 : 1,
            webcam.videoVerticallyMirrored ? -1 : 1,
            1);
        if (!sentframe && webcam.width != 16 && webcam.height != 16)
        {
            Debug.Log(webcam.width + " " + webcam.height);
            OnWebcamFrameReceived?.Invoke(resizedTexture);
            sentframe = true;
        }
    }

    void OnDestroy()
    {
        if (webcam != null && webcam.isPlaying)
            webcam.Stop();
        if (resizedTexture != null)
            resizedTexture.Release();
    }
}