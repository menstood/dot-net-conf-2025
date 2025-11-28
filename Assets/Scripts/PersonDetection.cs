using UnityEngine;
using System;
using Unity.InferenceEngine;
using System.Threading.Tasks;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Events;
public class PersonDetection : MonoBehaviour
{
    private const float INFERENCE_INTERVAL = .01f;
    public ModelAsset modelAsset;
    public bool isAnnotate;
    public UnityEvent<List<DetectionData>> OnDetect;
    public Color annotateColor;
    public GUIAnnotate annotator;

    public Texture debugTexture;

    private Model runtimeModel;

    private Tensor<float> inputTensor;
    private Tensor<float> outputTensor;
    private Worker worker;
    private bool inferencePending = false;
    private bool isInit = false;
    private Awaitable processAwaitable;
    private Coroutine inferenceCoroutine;
    private Texture webcamTexture;
    private List<DetectionData> detections;

    public void Init(Texture webcamTex)
    {
        if (isInit)
            return;
        detections = new List<DetectionData>();
        inputTensor = new Tensor<float>(new TensorShape(1, 3, webcamTex.height, webcamTex.width));
        Debug.Log($"Input tensor shape: {inputTensor.shape}");
        runtimeModel = ModelLoader.Load(modelAsset);
        worker = new Worker(runtimeModel, BackendType.GPUCompute);

        isInit = true;
    }
    private IEnumerator RunModel()
    {
        if (!isInit)
            yield break;

        var wait = new WaitForSeconds(INFERENCE_INTERVAL);
        while (true)
        {
            StartProcessFrames(webcamTexture);
            processAwaitable = Process();

            yield return processAwaitable;
            yield return wait;
        }
    }

    private async Awaitable Process()
    {
        worker.Schedule(inputTensor);
        outputTensor = worker.PeekOutput() as Tensor<float>;
        var cpTensor = await outputTensor.ReadbackAndCloneAsync();

        await ProcessOutput(cpTensor);
        cpTensor.Dispose();

    }
    async Awaitable ProcessOutput(Tensor<float> cpTensor)
    {
        detections.Clear();
        float[] data = cpTensor.DownloadToArray();
        int numDet = cpTensor.shape[1];
        YoloUtil.ProcessYoloPose(data, numDet, ref detections);
        if (detections.Count > 0)
            OnDetect.Invoke(detections);
    }


    public void StartProcessFrames(Texture frame)
    {
        TextureConverter.ToTensor(frame, inputTensor, new TextureTransform()
        .SetTensorLayout(TensorLayout.NCHW)
        .SetCoordOrigin(CoordOrigin.TopLeft) //For Streaming
        .SetChannelSwizzle(ChannelSwizzle.RGBA)
        .SetBroadcastChannels(false));
        // float[] test = inputTensor.DownloadToArray();

    }

    public void OnReceiveFrame(Texture frame)
    {
        Debug.Log("Get Frame");
        Init(frame);
        webcamTexture = frame;
        if (isAnnotate)
        annotator.Init(webcamTexture, ref detections);
        StartProcessFrames(webcamTexture);
        if (inferenceCoroutine == null)
            inferenceCoroutine = StartCoroutine(RunModel());
    }

    void OnDestroy()
    {

        StopCoroutine(inferenceCoroutine);

        if (worker != null)
            worker.Dispose();
        if (inputTensor != null)
            inputTensor.Dispose();
    }

}
