using UnityEngine;

/// <summary>
/// RitualRenderer — Procedurally constructs the pentagram's 5 star segments
/// at runtime and wires them into RitualSystem.
/// </summary>
[RequireComponent(typeof(RitualSystem))]
public class RitualRenderer : MonoBehaviour
{
    [Header("Pentagram Geometry")]
    public float radius = 0.5f;
    public float startAngleDegrees = 90f;
    public PentagramPlane plane = PentagramPlane.Y;

    [Header("Outer Ring")]
    public bool drawOuterCircle = true;
    public int circleSegments = 64;
    public Color circleColor = new Color(0.3f, 0f, 0f, 0.2f);
    public float circleWidth = 0.003f;

    [Header("Corner Nodes")]
    public bool spawnCornerNodes = true;
    public float nodeRadius = 0.015f;
    public Material nodeMaterial;

    private RitualSystem _ritual;
    private LineRenderer _circleLine;

    // Star edges: connect every other pentagon vertex to draw the star
    private static readonly (int a, int b)[] StarEdges =
    {
        (0, 2), (1, 3), (2, 4), (3, 0), (4, 1)
    };

    private void Awake()
    {
        _ritual = GetComponent<RitualSystem>();
    }

    private void Start()
    {
        BuildPentagram();
    }

    private void OnValidate()
    {
        if (Application.isPlaying && _ritual != null)
            BuildPentagram();
    }

    private void BuildPentagram()
    {
        // Compute the 5 star vertices
        Vector3[] verts = new Vector3[5];
        for (int i = 0; i < 5; i++)
        {
            float angle = Mathf.Deg2Rad * (startAngleDegrees + i * 72f);
            verts[i] = LocalToPlane(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius);
        }

        _ritual.segments = new PentagramSegment[5];

        for (int i = 0; i < 5; i++)
        {
            var (a, b) = StarEdges[i];

            // Always destroy any existing child with this name.
            // Unity's ?? operator does NOT catch destroyed-but-not-null objects,
            // which is what causes the MissingComponentException on LineRenderer.
            // Destroying and recreating fresh is the only safe approach.
            string segName = "Seg_" + i;
            Transform old = transform.Find(segName);
            if (old != null) Destroy(old.gameObject);

            GameObject segGO = new GameObject(segName);
            segGO.transform.SetParent(transform, false);

            // Add LineRenderer BEFORE PentagramSegment so that
            // PentagramSegment.Awake() finds it immediately via GetComponent.
            segGO.AddComponent<LineRenderer>();
            PentagramSegment seg = segGO.AddComponent<PentagramSegment>();

            seg.SetPoints(
                transform.TransformPoint(verts[a]),
                transform.TransformPoint(verts[b])
            );

            seg.Initialize(i, _ritual.manaPerSegment);
            _ritual.segments[i] = seg;
        }

        if (drawOuterCircle) BuildCircle();
        if (spawnCornerNodes) foreach (var v in verts) SpawnNode(transform.TransformPoint(v));
    }

    private void BuildCircle()
    {
        // Always destroy and recreate — same reason as segments above.
        Transform old = transform.Find("OuterCircle");
        if (old != null) Destroy(old.gameObject);

        GameObject go = new GameObject("OuterCircle");
        go.transform.SetParent(transform, false);

        _circleLine = go.AddComponent<LineRenderer>();
        _circleLine.positionCount = circleSegments + 1;
        _circleLine.loop = true;
        _circleLine.startWidth = circleWidth;
        _circleLine.endWidth = circleWidth;
        _circleLine.startColor = circleColor;
        _circleLine.endColor = circleColor;
        _circleLine.useWorldSpace = true;

        Shader shader = Shader.Find("Particles/Standard Unlit")
                     ?? Shader.Find("Universal Render Pipeline/Particles/Unlit")
                     ?? Shader.Find("Unlit/Color");
        _circleLine.material = new Material(shader);
        _circleLine.material.color = circleColor;

        for (int i = 0; i <= circleSegments; i++)
        {
            float angle = Mathf.Deg2Rad * (i * 360f / circleSegments);
            Vector3 local = LocalToPlane(
                Mathf.Cos(angle) * radius * 1.04f,
                Mathf.Sin(angle) * radius * 1.04f
            );
            _circleLine.SetPosition(i, transform.TransformPoint(local));
        }
    }

    private void SpawnNode(Vector3 worldPos)
    {
        GameObject node = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        node.transform.SetParent(transform);
        node.transform.position = worldPos;
        node.transform.localScale = Vector3.one * nodeRadius * 2f;
        Destroy(node.GetComponent<Collider>());

        Renderer r = node.GetComponent<Renderer>();
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;

        if (nodeMaterial != null)
        {
            r.material = nodeMaterial;
        }
        else
        {
            r.material.color = new Color(0.5f, 0f, 0f);
            r.material.EnableKeyword("_EMISSION");
            r.material.SetColor("_EmissionColor", new Color(1f, 0f, 0f) * 2f);
        }
    }

    private Vector3 LocalToPlane(float x, float y) => plane switch
    {
        PentagramPlane.Y => new Vector3(x, 0f, y),
        PentagramPlane.X => new Vector3(0f, x, y),
        _ => new Vector3(x, y, 0f),
    };

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.7f, 0f, 0f, 0.6f);
        Vector3[] verts = new Vector3[5];
        for (int i = 0; i < 5; i++)
        {
            float angle = Mathf.Deg2Rad * (startAngleDegrees + i * 72f);
            verts[i] = transform.TransformPoint(
                LocalToPlane(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius));
        }
        foreach (var (a, b) in StarEdges)
            Gizmos.DrawLine(verts[a], verts[b]);
    }

    public enum PentagramPlane { Z, Y, X }
}