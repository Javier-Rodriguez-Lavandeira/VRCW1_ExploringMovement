using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class BlobDetector : MonoBehaviour
{
    public TexturePainting painter;
    //public GameObject holdPrefab;

    [Header("Wall Mapping")]
    public Renderer wallRenderer;
    public float holdDepth = 0.15f;
    public float holdBaseSize = 0.2f;

    [Header("Detection")]
    public float threshold = 0.8f;
    public int minBlobSize = 50;

    [Header("Shape Detection")]
    public int slices = 4;
    public float varianceThreshold = 0.02f;
    public float symmetryThreshold = 0.15f;

    [Header("Shape Prefabs")]
    public GameObject rectangleHold;
    public GameObject triangleHold;
    public GameObject roundHold;

    private Texture2D readableTexture;

    public XRInputProvider inputProvider;
    private InputDevice handDevice;

    private List<GameObject> spawnedHolds = new List<GameObject>();

    public enum PaintTool
    {
        Brush,
        Eraser
    }

    public PaintTool currentTool = PaintTool.Brush;

    private void Start()
    {
        handDevice = inputProvider.RightHand;
    }

    private void Update()
    {
        if (!handDevice.isValid)
            handDevice = inputProvider.RightHand;

        /*if (handDevice.TryGetFeatureValue(CommonUsages.primaryButton, out bool gripPressed))
            if(gripPressed)
                ConfirmDrawing();*/

    }

    public void DetectBlobs()
    {
        readableTexture = painter.paintTexture;

        int width = readableTexture.width;
        int height = readableTexture.height;

        bool[,] visited = new bool[width, height];

        List<List<Vector2Int>> blobs = new List<List<Vector2Int>>();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (visited[x, y]) continue;

                Color pixel = readableTexture.GetPixel(x, y);

                if (IsWhite(pixel))
                {
                    List<Vector2Int> blob = FloodFill(x, y, visited);

                    if (blob.Count >= minBlobSize)
                    {
                        blobs.Add(blob);
                    }
                }
            }
        }

        SpawnHolds(blobs);
    }

    bool IsWhite(Color c)
    {
        return c.r > threshold && c.g > threshold && c.b > threshold;
    }

    List<Vector2Int> FloodFill(int startX, int startY, bool[,] visited)
    {
        List<Vector2Int> blobPixels = new List<Vector2Int>();
        Queue<Vector2Int> queue = new Queue<Vector2Int>();

        queue.Enqueue(new Vector2Int(startX, startY));

        int width = readableTexture.width;
        int height = readableTexture.height;

        while (queue.Count > 0)
        {
            Vector2Int p = queue.Dequeue();

            if (p.x < 0 || p.x >= width || p.y < 0 || p.y >= height)
                continue;

            if (visited[p.x, p.y])
                continue;

            visited[p.x, p.y] = true;

            Color pixel = readableTexture.GetPixel(p.x, p.y);

            if (!IsWhite(pixel))
                continue;

            blobPixels.Add(p);

            queue.Enqueue(new Vector2Int(p.x + 1, p.y));
            queue.Enqueue(new Vector2Int(p.x - 1, p.y));
            queue.Enqueue(new Vector2Int(p.x, p.y + 1));
            queue.Enqueue(new Vector2Int(p.x, p.y - 1));
        }

        return blobPixels;
    }

    void SpawnHolds(List<List<Vector2Int>> blobs)
    {
        foreach (var blob in blobs)
        {
            float maxX = 0, maxY = 0;
            float minX = 1000, minY = 1000;

            foreach(var item in blob)
            {
                if (item.x > maxX) maxX = item.x;
                else if (item.x < minX) minX = item.x;
                if (item.y > maxY) maxY = item.y;
                else if(item.y < minY) minY = item.y;
            }

            float width = maxX - minX;
            float height = maxY - minY;

            //List<float> widthProfile = ComputeWidthProfile(blob, minX, maxX, minY, maxY);
            //GameObject selectedPrefab = ClassifyShape(widthProfile);
            GameObject selectedPrefab = rectangleHold;

            float blobWidthUV = width / readableTexture.width;
            float blobHeightUV = height / readableTexture.height;

            MeshFilter mf = wallRenderer.GetComponent<MeshFilter>();
            Mesh mesh = mf.mesh;

            Vector3 size = mesh.bounds.size;

            float worldWidth = blobWidthUV * size.x;
            float worldHeight = blobHeightUV * size.y;

            Vector3 scale = selectedPrefab.transform.localScale;
            scale.x = worldWidth / holdBaseSize;
            scale.y = worldHeight / holdBaseSize;

            scale.z = Mathf.Max(scale.x, scale.y);

            

            Vector2 center = ComputeCenter(blob);

            Vector3 worldPos = ConvertUVToWorld(center, out Vector3 normal);

            Quaternion rotation = Quaternion.LookRotation(normal);
            rotation *= Quaternion.Euler(0f, 0f, Random.Range(-15f, 15f));

            GameObject hold = Instantiate(selectedPrefab, worldPos, rotation);
            hold.transform.localScale = scale;

            hold.name = "Painted_Hold";
            spawnedHolds.Add(hold);
        }
    }

    private void HandleEraserUpdates()
    {

    }

    /*private GameObject ClassifyShape(List<float> widthProfile)
    {

        float maxWidth = Mathf.Max(widthProfile.ToArray());

        for (int i = 0; i < widthProfile.Count; i++)
            widthProfile[i] /= maxWidth;

        if (widthProfile.Count < 2)
            return rectangleHold; // fallback seguro

        float variance = ComputeVariance(widthProfile);

        float symmetry = Mathf.Abs(
            widthProfile[0] - widthProfile[widthProfile.Count - 1]);

        bool increasing = widthProfile[0] < widthProfile[widthProfile.Count - 1];
        bool decreasing = widthProfile[0] > widthProfile[widthProfile.Count - 1];

        //RECTANGLE 
        if (variance < varianceThreshold)
            return rectangleHold;

        // TRIANGLE
        if (increasing || decreasing)
            return triangleHold;

        // ROUND
        if (symmetry < symmetryThreshold)
            return roundHold;

        
        return rectangleHold;
    }

    private List<float> ComputeWidthProfile(List<Vector2Int> blob, float minX, float maxX, float minY, float maxY)
    {
        List<float> profile = new List<float>();

        float sliceHeight = (maxY - minY) / slices;

        for (int i = 0; i < slices; i++)
        {
            int y = Mathf.RoundToInt(minY + sliceHeight * i);

            int firstX = -1;
            int lastX = -1;

            for (int x = (int)minX; x <= (int)maxX; x++)
            {
                if (IsWhite(readableTexture.GetPixel(x, y)))
                {
                    if (firstX == -1)
                        firstX = x;

                    lastX = x;
                }
            }

            if (firstX != -1)
            {
                float width = lastX - firstX;
                profile.Add(width);
            }
        }

        return profile;
    }

    float ComputeVariance(List<float> values)
    {
        float mean = 0f;

        foreach (float v in values)
            mean += v;

        mean /= values.Count;

        float variance = 0f;

        foreach (float v in values)
            variance += Mathf.Pow(v - mean, 2);

        return variance / values.Count;
    }*/

    Vector2 ComputeCenter(List<Vector2Int> blob)
    {
        float sumX = 0;
        float sumY = 0;

        foreach (var p in blob)
        {
            sumX += p.x;
            sumY += p.y;
        }

        return new Vector2(sumX / blob.Count, sumY / blob.Count);
    }

    Vector3 ConvertUVToWorld(Vector2 pixelPos, out Vector3 normal)
    {
        float u = pixelPos.x / readableTexture.width;
        float v = pixelPos.y / readableTexture.height;

        MeshFilter mf = wallRenderer.GetComponent<MeshFilter>();
        Mesh mesh = mf.mesh;

        Vector3 size = mesh.bounds.size;

        Vector3 localPos = new Vector3(
            (u - 0.5f) * size.x,
            -(v - 0.5f) * size.y,
            0f
        );

        normal = wallRenderer.transform.forward;

        return wallRenderer.transform.TransformPoint(localPos)
               + wallRenderer.transform.forward * holdDepth;
    }

    public void ClearTexture()
    {
        // clear texture
        painter.ClearTexture();
        
        // destroy all holds
        foreach (var hold in spawnedHolds)
        {
            if (hold != null)
                Destroy(hold);
        }
        spawnedHolds.Clear();

    }

    public void SetBrush()
    {
        currentTool = PaintTool.Brush;
    }

    public void SetEraser()
    {
        currentTool = PaintTool.Eraser;
    }

    public void ConfirmDrawing()
    {
        foreach (var hold in spawnedHolds)
        {
            if (hold != null)
                Destroy(hold);
        }
        spawnedHolds.Clear();
        DetectBlobs();
    }


}
