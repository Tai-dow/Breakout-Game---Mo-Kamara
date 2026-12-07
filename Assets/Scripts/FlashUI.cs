using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class FlashUI : MonoBehaviour 
{
    private Image panelImage;
    private Coroutine flashRoutine;

    private float flashDuration = 0.3f;

    private Color flashColor = new Color(1, 0, 0.5f);

    void Awake()
    {
        panelImage = GetComponent<Image>();
        panelImage.color = new Color(0, 0, 0, 0);
    }

    public void Flash()
    {
        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashRoutine = StartCoroutine(FlashCoroutine());
    }

    private IEnumerator FlashCoroutine()
    {
        float t = 0;
        while (t < flashDuration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(0.5f, 0f, t / flashDuration);
            panelImage.color = new Color(1, 0, 0, alpha);
            yield return null;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

// Intention was to make the screen flash red but I failed to do so