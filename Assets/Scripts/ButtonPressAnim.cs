using System.Collections;
using UnityEngine;

public class ButtonPressAnim : MonoBehaviour
{

    private Renderer rend;
    private Color originalColor;
    private Material mat;

    private bool isPressing = false;

    void Start()
    {
        rend = GetComponent<Renderer>();
        mat = rend.material;
        originalColor = mat.color;
    }


    public void AnimatePress()
    {
        if (isPressing) return;

        StopAllCoroutines();
        StartCoroutine(PressRoutine());
    }

    IEnumerator PressRoutine()
    {
        isPressing = true;

        Vector3 start = transform.localPosition;
        Vector3 pressed = start + transform.localRotation * -Vector3.forward * 0.01f;

        float t = 0;

        while (t < 1)
        {
            t += Time.deltaTime * 15f;
            transform.localPosition = Vector3.Lerp(start, pressed, t);
            yield return null;
        }

        t = 0;

        while (t < 1)
        {
            t += Time.deltaTime * 15f;
            transform.localPosition = Vector3.Lerp(pressed, start, t);
            yield return null;
        }

        transform.localPosition = start;
        isPressing = false;
    }

    public void highLightCube()
    {
        mat.color = Color.green;
    }

    public void cubeBackToNormal()
    {
        mat.color = originalColor;
    }
}
