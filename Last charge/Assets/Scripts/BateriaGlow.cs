using UnityEngine;

public class BateriaGlow : MonoBehaviour
{
    public Color cor = new Color(1f, 0.9f, 0.3f, 0.8f);
    public float tamanho = 1.5f;
    public float pulsar = 0.15f;

    Transform halo;
    Camera cam;

    void Start()
    {
        cam = Camera.main;

        int res = 128;
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float dx = (x / (res - 1f) - 0.5f) * 2f;
                float dy = (y / (res - 1f) - 0.5f) * 2f;
                float d = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
                float a = Mathf.Pow(1f - d, 2.5f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();

        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, res, res), new Vector2(0.5f, 0.5f), res);

        GameObject obj = new GameObject("Halo");
        halo = obj.transform;
        halo.SetParent(transform, false);

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = cor;
        sr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        sr.receiveShadows = false;
    }

    void LateUpdate()
    {
        if (halo == null) return;
        if (cam == null) { cam = Camera.main; if (cam == null) return; }

        halo.rotation = cam.transform.rotation;

        float pulso = 1f + Mathf.Sin(Time.time * 3f) * pulsar;
        halo.localScale = Vector3.one * (tamanho * pulso / transform.lossyScale.x);
    }
}