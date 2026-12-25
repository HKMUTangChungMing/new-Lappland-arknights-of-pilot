using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeSpawnScript : MonoBehaviour
{
    public GameObject pipe;
    public float spawnRate = 2;
    private float timer = 0;
    public float heightoffset = 10;

    // 牆從畫面最右邊出現：true = 喺鏡頭右邊界外生成，滑入畫面
    public bool spawnAtScreenRightEdge = true;


    // Start is called before the first frame update
    void Start()
    {
        spawnPipe();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < spawnRate)
        {
             timer = timer + Time.deltaTime;
        }
        else
        {
            spawnPipe();
            timer = 0;
        }
    }

    void spawnPipe()
    {
        float lowestPoint = transform.position.y - heightoffset;
        float highestPoint = transform.position.y + heightoffset;

        float spawnX = transform.position.x;
        if (spawnAtScreenRightEdge && Camera.main != null)
        {
            // 鏡頭右邊界 (每次重新計算，適應唔同解像度/視窗大小)
            Camera cam = Camera.main;
            float rightEdge = cam.ViewportToWorldPoint(new Vector3(1f, 0.5f, -cam.transform.position.z)).x;
            spawnX = rightEdge + GetPipeHalfWidth();
        }

        Instantiate(pipe, new Vector3(spawnX, Random.Range(lowestPoint, highestPoint), 0), transform.rotation);
    }

    // 用 a.png 牆 sprite 嘅闊度，令牆啱啱喺畫面外，之後由最右邊滑入
    float GetPipeHalfWidth()
    {
        float halfWidth = 0f;
        foreach (SpriteRenderer sr in pipe.GetComponentsInChildren<SpriteRenderer>())
        {
            if (sr.sprite == null) continue;
            float w = sr.sprite.bounds.extents.x * Mathf.Abs(sr.transform.lossyScale.x);
            if (w > halfWidth) halfWidth = w;
        }
        return halfWidth;
    }
}
