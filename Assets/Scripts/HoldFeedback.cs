using UnityEngine;

public class HoldFeedback : MonoBehaviour
{
    
    public Color usedColor = Color.gray;

    private Renderer rend;
    private Material mat;

    private Color originalColor;

    void Start()
    {
        rend = GetComponent<Renderer>();
        mat = rend.material;
        originalColor = mat.color;
    }

    public void MarkUsed()
    {
        mat.color = usedColor;
    }
}
