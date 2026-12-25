using UnityEngine;

// 雲由右向左移動，同時上下飄吓飄吓，出咗畫面左邊就刪除
public class CloudMoveScript : MonoBehaviour
{
    public float speed = 3f;
    public float bobAmplitude = 1f;
    public float bobFrequency = 0.8f;
    public float destroyX = -40f;

    // 透明度：喺 minAlpha 同 maxAlpha 之間慢慢變 (時透明、時不透明)
    public float minAlpha = 0.15f;
    public float maxAlpha = 1f;
    public float fadeFrequency = 0.25f;

    private float baseY;
    private float phase;
    private float fadePhase;
    private SpriteRenderer sr;

    void Start()
    {
        baseY = transform.position.y;
        phase = Random.Range(0f, Mathf.PI * 2f);
        fadePhase = Random.Range(0f, Mathf.PI * 2f);
        sr = GetComponent<SpriteRenderer>();
        UpdateAlpha();
    }

    void UpdateAlpha()
    {
        if (sr == null) return;
        float t = (Mathf.Sin(Time.time * fadeFrequency * Mathf.PI * 2f + fadePhase) + 1f) * 0.5f;
        Color c = sr.color;
        c.a = Mathf.Lerp(minAlpha, maxAlpha, t);
        sr.color = c;
    }

    void Update()
    {
        Vector3 p = transform.position;
        p.x -= speed * Time.deltaTime;
        p.y = baseY + Mathf.Sin(Time.time * bobFrequency * Mathf.PI * 2f + phase) * bobAmplitude;
        transform.position = p;
        UpdateAlpha();

        if (p.x < destroyX)
        {
            Destroy(gameObject);
        }
    }
}
