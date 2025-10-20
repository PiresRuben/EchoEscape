using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

// On s'assure que le composant Image est bien présent
[RequireComponent(typeof(Image))]
public class UIWaveEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    // Référence vers le matériel de l'image du bouton, que l'on va manipuler
    private Material imageMaterial;

    // Paramètres de l'onde
    [Tooltip("La durée de l'animation de l'onde en secondes.")]
    [SerializeField] private float waveDuration = 0.7f;

    [Tooltip("La couleur de l'onde.")]
    [SerializeField] private Color waveColor = Color.white;

    // Identifiants des propriétés du shader (pour éviter les erreurs de frappe)
    private static readonly int WaveOriginID = Shader.PropertyToID("_WaveOrigin");
    private static readonly int WaveProgressID = Shader.PropertyToID("_WaveProgress");
    private static readonly int WaveColorID = Shader.PropertyToID("_WaveColor");

    private Coroutine waveCoroutine;

    void Awake()
    {
        // On récupère le composant Image
        Image image = GetComponent<Image>();

        // Très important : On crée une instance du matériel pour ce bouton uniquement.
        imageMaterial = new Material(image.material);
        image.material = imageMaterial;

        // AJOUTEZ CETTE LIGNE CI-DESSOUS
        // On initialise la progression à -1 pour que l'onde soit "éteinte" au démarrage.
        imageMaterial.SetFloat(WaveProgressID, -1);
    }

    // Cette fonction est appelée automatiquement quand le curseur entre dans la zone du bouton
    public void OnPointerEnter(PointerEventData eventData)
    {
        // Si une animation est déjà en cours, on l'arrête
        if (waveCoroutine != null)
        {
            StopCoroutine(waveCoroutine);
        }

        // On lance la nouvelle animation
        waveCoroutine = StartCoroutine(AnimateWave(eventData));
    }

    // Cette fonction est appelée quand le curseur sort (optionnel, mais propre)
    public void OnPointerExit(PointerEventData eventData)
    {
        // On pourrait vouloir arrêter l'onde si le curseur sort, mais la laisser finir est plus joli.
        // Si besoin, on pourrait ajouter ici : StopCoroutine(waveCoroutine);
    }

    private IEnumerator AnimateWave(PointerEventData eventData)
    {
        // On récupère la position locale du curseur dans le RectTransform du bouton
        RectTransform rectTransform = (RectTransform)transform;
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, eventData.pressEventCamera, out localPoint);

        // On normalise cette position entre (0,0) et (1,1) pour le shader (UV coordinates)
        Vector2 uvPoint = new Vector2(
            (localPoint.x / rectTransform.rect.width) + rectTransform.pivot.x,
            (localPoint.y / rectTransform.rect.height) + rectTransform.pivot.y
        );

        imageMaterial.SetVector(WaveOriginID, uvPoint);
        imageMaterial.SetColor(WaveColorID, waveColor);

        float elapsedTime = 0f;
        while (elapsedTime < waveDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;
            float progress = elapsedTime / waveDuration;
            imageMaterial.SetFloat(WaveProgressID, progress);

            yield return null;
        }

        imageMaterial.SetFloat(WaveProgressID, -1);
    }
}