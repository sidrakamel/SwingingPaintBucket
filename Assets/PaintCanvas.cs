using UnityEngine;

public class PaintCanvas : MonoBehaviour
{
    [Header("References")]
    public Transform ball;

    [Header("Texture Settings")]
    public int textureSize = 1024;
    public Color paintColor = Color.red;
    public int brushSize = 3;          // تم تقليلها لتطابق سماكة خيط الطلاء تماماً

    [Header("Inversion Fix")]
    public bool flipX = false;
    public bool flipZ = false;

    private Texture2D texture;
    private MeshRenderer meshRenderer;

    // متغيرات لمراقبة آخر موقع تم الرسم فيه لمنع التحديثات المكررة والثقيلة
    private int lastPixelX = -1;
    private int lastPixelY = -1;

    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();

        // إنشاء النسيج مع تمرير الخيار false في النهاية لإلغاء الـ Mipmaps كلياً وتحسين الأداء هائلاً
        texture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false);

        ClearCanvas();

        meshRenderer.material.mainTexture = texture;
    }

    void Update()
    {
        if (ball == null || texture == null) return;

        // تحويل موقع الدلو إلى إحداثيات اللوحة المحلية
        Vector3 localPos = transform.InverseTransformPoint(ball.position);

        // تحويل النطاق إلى UV (من 0 إلى 1)
        float u = (localPos.x / 10f) + 0.5f;
        float v = (localPos.z / 10f) + 0.5f;

        if (flipX) u = 1f - u;
        if (flipZ) v = 1f - v;

        if (u >= 0f && u <= 1f && v >= 0f && v <= 1f)
        {
            int pixelX = (int)(u * textureSize);
            int pixelY = (int)(v * textureSize);

            // تحسين الأداء الحرج: لا نرسم ولا نرفع لكرت الشاشة إلا إذا انتقل الدلو لبكسل جديد فعلياً
            if (pixelX != lastPixelX || pixelY != lastPixelY)
            {
                DrawBrushCircle(pixelX, pixelY);

                // تمرير false هنا هو السر الذي يقضي على الـ Lag والتأخير الزمني تماماً
                texture.Apply(false);

                lastPixelX = pixelX;
                lastPixelY = pixelY;
            }
        }
    }

    void DrawBrushCircle(int cx, int cy)
    {
        for (int x = -brushSize; x <= brushSize; x++)
        {
            for (int y = -brushSize; y <= brushSize; y++)
            {
                if (x * x + y * y <= brushSize * brushSize)
                {
                    int px = cx + x;
                    int py = cy + y;

                    if (px >= 0 && px < textureSize && py >= 0 && py < textureSize)
                    {
                        texture.SetPixel(px, py, paintColor);
                    }
                }
            }
        }
    }

    /// <summary>
    /// يمسح اللوحة بالكامل ويعيدها إلى اللون الأبيض النظيف.
    /// يُستدعى عند الضغط على زر "تطبيق / إعادة التجربة" حتى لا تتراكم رسومات التجارب السابقة.
    /// </summary>
    public void ClearCanvas()
    {
        if (texture == null) return;

        Color[] blankColors = new Color[textureSize * textureSize];
        for (int i = 0; i < blankColors.Length; i++) blankColors[i] = Color.white;

        texture.SetPixels(blankColors);
        texture.Apply(false);

        // إعادة تعيين آخر بكسل مرسوم حتى يبدأ الرسم من جديد بشكل صحيح
        lastPixelX = -1;
        lastPixelY = -1;
    }
}