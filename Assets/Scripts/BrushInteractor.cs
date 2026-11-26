using UnityEngine;

public class BrushInteractor : MonoBehaviour
{
    public float paintDistance = 0.05f;

    AudioSource audioSource;
    bool isPainting;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        RaycastHit hit;
        bool hitTablet = false;

        if (Physics.Raycast(transform.position, transform.forward, out hit, paintDistance))
        {
            if (hit.collider.CompareTag("Tablet"))
            {
                hitTablet = true;
                TexturePainting painter = hit.transform.gameObject.GetComponent<TexturePainting>();

                painter.Paint(hit.textureCoord);
                if(painter.currentInk <= 0)
                {
                    hitTablet=false;
                }
                
            } 

        }
        HandleAudio(hitTablet);
    }

    private void HandleAudio(bool paintingNow)
    {
        if (paintingNow && !isPainting)
        {
            audioSource.Play();
            isPainting = true;
        }
        else if (!paintingNow && isPainting)
        {
            audioSource.Stop();
            isPainting = false;
        }
    }
}
