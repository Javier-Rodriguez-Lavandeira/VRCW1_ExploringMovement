using UnityEngine;
using static BlobDetector;

public class TexturePainting : MonoBehaviour
{
    public RenderTexture renderTexture;
    public Texture2D paintTexture;
    public BlobDetector detector;


    [Header("Brush")]
    public int brushSize = 8;
    public Color brushColor = Color.white;
    public Color erasorColor = Color.black;

    [Header("Ink System")]
    public float maxInk = 5000f;
    public float currentInk;
    public float inkCostPerPixel = 1f;

    void Start()
    {
        paintTexture = new Texture2D(renderTexture.width, renderTexture.height);

        currentInk = maxInk;
        ClearTexture();
    }

    public void Paint(Vector2 uv)
    {
        if (currentInk <= 0f && detector.currentTool == PaintTool.Brush)
            return;

        Color paintColor = (detector.currentTool == PaintTool.Brush)
                   ? brushColor
                   : erasorColor;

        int x = (int)(uv.x * paintTexture.width);
        int y = (int)(uv.y * paintTexture.height);

        float inkSpent = 0f;

        for (int i = -brushSize; i < brushSize; i++)
        {
            for (int j = -brushSize; j < brushSize; j++)
            {
                if (x + i < 0 || x + i >= paintTexture.width) continue;
                if (y + j < 0 || y + j >= paintTexture.height) continue;

                float dist = i * i + j * j;
                if (dist > brushSize * brushSize)
                    continue;

                Color existing = paintTexture.GetPixel(x + i, y + j);

                if (ColorsAreEqual(existing, paintColor))
                    continue;

                paintTexture.SetPixel(x + i, y + j, paintColor);

                if (detector.currentTool == PaintTool.Brush)
                {
                    currentInk -= inkCostPerPixel;
                    inkSpent += inkCostPerPixel;
                }
                else // ERASER
                {
                    //if (ColorsAreEqual(existing, Color.white))
                    currentInk += inkCostPerPixel;

                    currentInk = Mathf.Clamp(currentInk, 0f, maxInk);

                }
            }
        }

        if (inkSpent > 0f || detector.currentTool == PaintTool.Eraser)
        {
            paintTexture.Apply();
            Graphics.Blit(paintTexture, renderTexture);
        }
        
    }

    public void ClearTexture()
    {
        Color[] pixels = new Color[paintTexture.width * paintTexture.height];

        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = Color.black;

        paintTexture.SetPixels(pixels);
        paintTexture.Apply();

        Graphics.Blit(paintTexture, renderTexture);

        SetPlayerInk(maxInk);
    }

    bool ColorsAreEqual(Color a, Color b)
    {
        return Mathf.Abs(a.r - b.r) < 0.01f &&
               Mathf.Abs(a.g - b.g) < 0.01f &&
               Mathf.Abs(a.b - b.b) < 0.01f;
    }

    public void SetBrushSize(int size)
    {
        brushSize += size;
    }

    public void increaseInk(float ink)
    {
        currentInk += ink;
    }

    public void SetPlayerInk(float amount)
    {
        // set current ink as player ink
        //maxInk = amount;
        currentInk = amount;
    }

    public void RefillInk()
    {
        // Refill all the ink
        currentInk = maxInk;
    }

    public float InkPercentage()
    {
        return currentInk / maxInk;
    }
}
