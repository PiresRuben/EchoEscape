using UnityEngine;
using UnityEngine.EventSystems;

public class UIEchoWaveTrigger : MonoBehaviour, IPointerEnterHandler
{
    public float echoIntensity = 0.8f;
    public float distanceFromCamera = 2.0f;
    public float verticalOffset = -0.5f;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (Camera.main == null || EchoWaveManager.Instance == null)
            return;

        // Position fixe dans l'espace monde : juste devant la caméra
        Vector3 spawnPos = Camera.main.transform.position +
                           Camera.main.transform.forward * distanceFromCamera +
                           Vector3.up * verticalOffset;

        EchoWaveManager.Instance.EmitDefaultWave(spawnPos, echoIntensity);
    }
}
