using UnityEngine;

// 不斷喺畫面右邊生成 cloud 雲，由右向左飄過。
// 每朵雲大細、速度、高度、飄動幅度都係隨機，
// 圖層亦隨機：喺牆 (a 圖) 後面 / 牆前面但喺角色後面 / 蓋過角色。
public class CloudSpawnScript : MonoBehaviour
{
    public Sprite cloudSprite;

    [Header("生成時間 (秒)")]
    public float minSpawnInterval = 1.5f;
    public float maxSpawnInterval = 4f;
    public int cloudsOnScreenAtStart = 3;

    [Header("大細")]
    public float minScale = 0.6f;
    public float maxScale = 2.5f;

    [Header("移動")]
    public float minSpeed = 2f;
    public float maxSpeed = 5f;
    public float minBobAmplitude = 0.3f;
    public float maxBobAmplitude = 1.5f;
    public float minBobFrequency = 0.4f;
    public float maxBobFrequency = 1.2f;

    [Header("透明度 (時透明、時不透明)")]
    [Range(0f, 1f)] public float minAlpha = 0.15f;
    [Range(0f, 1f)] public float maxAlpha = 1f;
    public float minFadeFrequency = 0.15f; // 每秒變化次數
    public float maxFadeFrequency = 0.5f;

    [Header("圖層 (Sorting Order)")]
    // 牆 (a 圖) = 2，角色 = 4，背景 Plane 係不透明所以雲一定喺佢前面
    public int behindWallsOrder = 1;
    public int betweenWallsAndBirdOrder = 3;
    public int aboveBirdOrder = 5;
    [Range(0f, 1f)] public float chanceBehindWalls = 0.4f;
    [Range(0f, 1f)] public float chanceAboveBird = 0.2f;

    private float timer;
    private float nextSpawn;

    void Start()
    {
        // 開波時畫面已經有幾朵雲
        Camera cam = Camera.main;
        for (int i = 0; i < cloudsOnScreenAtStart; i++)
        {
            float x = Random.Range(LeftEdge(cam), RightEdge(cam));
            SpawnCloud(x);
        }
        nextSpawn = Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= nextSpawn)
        {
            timer = 0f;
            nextSpawn = Random.Range(minSpawnInterval, maxSpawnInterval);
            SpawnCloud(float.NaN);
        }
    }

    void SpawnCloud(float x)
    {
        if (cloudSprite == null) return;
        Camera cam = Camera.main;

        GameObject cloud = new GameObject("Cloud");
        SpriteRenderer sr = cloud.AddComponent<SpriteRenderer>();
        sr.sprite = cloudSprite;

        float scale = Random.Range(minScale, maxScale);
        cloud.transform.localScale = new Vector3(scale, scale, 1f);

        // 隨機圖層
        float roll = Random.value;
        if (roll < chanceBehindWalls) sr.sortingOrder = behindWallsOrder;
        else if (roll < chanceBehindWalls + chanceAboveBird) sr.sortingOrder = aboveBirdOrder;
        else sr.sortingOrder = betweenWallsAndBirdOrder;

        float halfWidth = cloudSprite.bounds.extents.x * scale;
        if (float.IsNaN(x)) x = RightEdge(cam) + halfWidth; // 喺畫面右邊外生成

        float halfHeight = cam != null ? cam.orthographicSize : 15f;
        float camY = cam != null ? cam.transform.position.y : 0f;
        float y = camY + Random.Range(-halfHeight * 0.8f, halfHeight * 0.8f);
        cloud.transform.position = new Vector3(x, y, 0f);

        CloudMoveScript move = cloud.AddComponent<CloudMoveScript>();
        move.speed = Random.Range(minSpeed, maxSpeed);
        move.bobAmplitude = Random.Range(minBobAmplitude, maxBobAmplitude);
        move.bobFrequency = Random.Range(minBobFrequency, maxBobFrequency);
        move.destroyX = LeftEdge(cam) - halfWidth;
        move.minAlpha = minAlpha;
        move.maxAlpha = maxAlpha;
        move.fadeFrequency = Random.Range(minFadeFrequency, maxFadeFrequency);
    }

    float RightEdge(Camera cam)
    {
        if (cam == null) return 27f;
        return cam.ViewportToWorldPoint(new Vector3(1f, 0.5f, -cam.transform.position.z)).x;
    }

    float LeftEdge(Camera cam)
    {
        if (cam == null) return -27f;
        return cam.ViewportToWorldPoint(new Vector3(0f, 0.5f, -cam.transform.position.z)).x;
    }
}
