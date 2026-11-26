using UnityEngine;
using UnityEngine.UI;

public class InkBarScript : MonoBehaviour
{
    public TexturePainting painter;
    public Slider inkSlider;

    public float smoothSpeed = 10f;

    void Update()
    {
        float target = painter.InkPercentage();
        inkSlider.value = Mathf.Lerp(inkSlider.value, target, Time.deltaTime * smoothSpeed);
    }

}
