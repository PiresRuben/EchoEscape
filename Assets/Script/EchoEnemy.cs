using UnityEngine;

[RequireComponent(typeof(Collider))]
public class EchoEnemy : MonoBehaviour
{
    [Header("Behaviour")]
    public float hearingRadius = 10f;
    public float chaseDuration = 5f;
    public float moveSpeed = 3f;

    [Header("Visuals")]
    public Renderer enemyRenderer;
    public Color alertColor = Color.red;
    public Color defaultColor = Color.black;

    [Header("Collision")]

    Transform player;
    float chaseTimer;
    Material mat;

    public EchoPlayerController playerController; // assignable dans l’inspector


    void Start()
    {
        if (playerController == null)
            playerController = FindFirstObjectByType<EchoPlayerController>();

        if (playerController != null)
            player = playerController.transform;

        if (enemyRenderer == null)
            enemyRenderer = GetComponent<Renderer>();

        mat = enemyRenderer.material;
        mat.color = defaultColor;
    }


    public void TriggerWaveReaction(Vector3 source)
    {
        float dist = Vector3.Distance(transform.position, source);
        if (dist <= hearingRadius)
        {
            chaseTimer = chaseDuration;
        }
    }

    void Update()
    {
        if (chaseTimer > 0f)
        {
            chaseTimer -= Time.deltaTime;

            mat.color = alertColor;

            if (player != null)
            {
                Vector3 dir = (player.position - transform.position).normalized;
                transform.position += dir * moveSpeed * Time.deltaTime;
            }
        }
        else
        {
            mat.color = defaultColor;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<EchoPlayerController>())
        {
            GameManager.Instance?.TriggerGameOver();
        }
    }
}
