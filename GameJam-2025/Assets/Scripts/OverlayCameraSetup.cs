using UnityEngine;
using UnityEngine.Rendering.Universal;

public class OverlayCameraSetup : MonoBehaviour
{
    [SerializeField] private LayerMask overlayLayerMask;

    void Start()
    {
        // Base Camera取得
        var baseCam = Camera.main;
        var baseData = baseCam.GetUniversalAdditionalCameraData();
        baseData.renderType = CameraRenderType.Base;

        // Overlay Camera作成
        GameObject overlayCamObj = new GameObject("OverlayCamera");
        var overlayCam = overlayCamObj.AddComponent<Camera>();
        overlayCam.clearFlags = CameraClearFlags.Depth;  // 背景はクリアしない
        overlayCam.cullingMask = overlayLayerMask;        // 対象レイヤーのみ描画

        // Universal Additional Camera Data
        var overlayData = overlayCam.GetUniversalAdditionalCameraData();
        overlayData.renderType = CameraRenderType.Overlay;
        overlayData.renderPostProcessing = false; // ←ここが重要！

        // スタックに追加
        baseData.cameraStack.Add(overlayCam);
    }
}
