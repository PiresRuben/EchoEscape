using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIWaveShaderController : MonoBehaviour, IPointerEnterHandler
{
    public RawImage waveImage;
    public float animationDuration = 0.5f;
    public float maxRadius = 1.5f;

    Material matInstance;
    float timer = 0f;
    bool playing = false;

    void Start()
    {
        if (waveImage != null)
        {
            matInstance = Instantiate(waveImage.material);
            waveImage.material = matInstance;
            matInstance.SetFloat("_Radius", 0f);
        }
    }

    void Update()
    {
        if (!playing || matInstance == null) return;

        timer += Time.unscaledDeltaTime;
        float t = timer / animationDuration;

        float radius = Mathf.Lerp(0f, maxRadius, t);
        float fade = 1.0f - t;

        matInstance.SetFloat("_Radius", radius);
        waveImage.canvasRenderer.SetAlpha(fade);

        if (t >= 1f) playing = false;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (waveImage == null || matInstance == null) return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            GetComponent<RectTransform>(),
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPos);

        // Normaliser les coordonnées dans le bouton
        RectTransform rt = GetComponent<RectTransform>();
        Vector2 size = rt.rect.size;
        Vector2 uvCenter = (localPos + size * 0.5f) / size;

        matInstance.SetVector("_Center", uvCenter);
        matInstance.SetFloat("_Radius", 0f);

        waveImage.canvasRenderer.SetAlpha(1f);
        timer = 0f;
        playing = true;
    }
}
