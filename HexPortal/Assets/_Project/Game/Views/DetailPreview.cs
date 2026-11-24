using HexPortal.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace HexPortal.Game
{
    /// <summary>
    /// UX-11 (GUI 3.2): the rotating 3D model in the detail panel. A dedicated camera renders one model into a small
    /// RenderTexture shown as the preview element's background. The model is fitted by its mesh bounds (scale and centre),
    /// so tall (tower) or wide models never overflow and new models need no hand-set scale. The camera only renders
    /// while the panel shows a model (cheap on mobile). The stage sits far outside the board camera's far clip and on its
    /// own layer.
    /// </summary>
    public sealed class DetailPreview : MonoBehaviour
    {
        const int Layer = 31;            // unnamed user layer; only the preview camera renders it
        const int TextureSize = 256;
        const float OrthoSize = 0.62f;   // half view height; the fitted model spans at most 1 unit
        const float Tilt = 14f;          // degrees the camera looks down
        const float DegreesPerSecond = 40f;
        static readonly Vector3 StagePos = new Vector3(5000f, 0f, 5000f);

        Camera cam;
        Transform pivot;
        MeshFilter filter;
        MeshRenderer meshRenderer;
        RenderTexture rt;
        VisualElement target;

        public bool Showing { get; private set; }
        public RenderTexture Texture => rt;

        public static DetailPreview Create(Transform parent, VisualElement target)
        {
            var go = new GameObject("DetailPreview");
            go.transform.SetParent(parent, false);
            go.transform.position = StagePos;
            var p = go.AddComponent<DetailPreview>();
            p.target = target;
            p.rt = new RenderTexture(TextureSize, TextureSize, 16) { name = "DetailPreviewRT", antiAliasing = 2 };
            p.pivot = new GameObject("Pivot").transform;
            p.pivot.SetParent(go.transform, false);
            var model = new GameObject("Model");
            model.layer = Layer;
            model.transform.SetParent(p.pivot, false);
            p.filter = model.AddComponent<MeshFilter>();
            p.meshRenderer = model.AddComponent<MeshRenderer>();
            p.meshRenderer.sharedMaterial = Gfx.Opaque;
            p.meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var camGo = new GameObject("PreviewCamera");
            camGo.transform.SetParent(go.transform, false);
            float rad = Tilt * Mathf.Deg2Rad;
            camGo.transform.localPosition = new Vector3(0f, Mathf.Sin(rad) * 5f, -Mathf.Cos(rad) * 5f);
            camGo.transform.localRotation = Quaternion.Euler(Tilt, 0f, 0f);
            p.cam = camGo.AddComponent<Camera>();
            p.cam.orthographic = true;
            p.cam.orthographicSize = OrthoSize;
            p.cam.nearClipPlane = 1f;
            p.cam.farClipPlane = 10f;
            p.cam.cullingMask = 1 << Layer;
            p.cam.clearFlags = CameraClearFlags.SolidColor;
            p.cam.backgroundColor = new Color(0.84f, 0.88f, 0.94f, 1f);
            p.cam.targetTexture = p.rt;
            p.cam.enabled = false;
            target.style.backgroundImage = Background.FromRenderTexture(p.rt);
            return p;
        }

        /// <summary>Shows a mesh in the given colours, fitted to the view. null hides the model (e.g. support cards).</summary>
        public void Show(Mesh mesh, Color color)
        {
            Showing = mesh != null;
            cam.enabled = Showing;
            meshRenderer.enabled = Showing;
            target.style.backgroundImage = Showing ? Background.FromRenderTexture(rt) : new StyleBackground(StyleKeyword.None);
            if (!Showing) return;
            if (filter.sharedMesh != mesh) { filter.sharedMesh = mesh; Fit(mesh.bounds); }
            Gfx.SetColor(meshRenderer, color);
        }

        public void Hide() => Show(null, Color.white);

        /// <summary>Scale and centre from the bounds: the rotation-invariant bounding cylinder (height × diameter) is
        /// scaled to span at most 1 unit and centred on the pivot.</summary>
        void Fit(Bounds b)
        {
            float radius = Mathf.Sqrt(b.extents.x * b.extents.x + b.extents.z * b.extents.z);
            float span = Mathf.Max(b.size.y, 2f * radius, 0.0001f);
            float s = 1f / span;
            var t = filter.transform;
            t.localScale = new Vector3(s, s, s);
            t.localPosition = new Vector3(-b.center.x * s, -b.center.y * s, -b.center.z * s);
        }

        /// <summary>Test hook: every corner of the fitted model's bounding cylinder box, at any rotation, projects inside
        /// the preview camera's view.</summary>
        public bool ModelFitsView()
        {
            if (!Showing) return true;
            var b = filter.sharedMesh.bounds;
            float radius = Mathf.Sqrt(b.extents.x * b.extents.x + b.extents.z * b.extents.z);
            for (int a = 0; a < 360; a += 15)
                for (int i = 0; i < 16; i++)
                {
                    float ang = (a + (i % 8) * 45) * Mathf.Deg2Rad;
                    var local = new Vector3(b.center.x + Mathf.Cos(ang) * radius, i < 8 ? b.min.y : b.max.y, b.center.z + Mathf.Sin(ang) * radius);
                    var world = filter.transform.TransformPoint(local);
                    world = pivot.position + Quaternion.Euler(0f, a, 0f) * (world - pivot.position);
                    var vp = cam.WorldToViewportPoint(world);
                    if (vp.x < 0f || vp.x > 1f || vp.y < 0f || vp.y > 1f) return false;
                }
            return true;
        }

        void Update()
        {
            if (Showing) pivot.Rotate(0f, DegreesPerSecond * Time.unscaledDeltaTime, 0f, Space.Self);
        }

        void OnDestroy()
        {
            if (rt != null) { rt.Release(); Destroy(rt); }
        }
    }
}
