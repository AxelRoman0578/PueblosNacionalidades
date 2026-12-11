using UnityEngine;
using UnityEngine.UI;

// Vector icons remain sharp at any Canvas scale and do not need downloaded assets.
[RequireComponent(typeof(CanvasRenderer))]
public class ArPhotoIcon : MaskableGraphic
{
    public enum Shape { Back, Shutter, Flip, Close }
    public Shape shape;
    public Color background = new Color(0.035f, 0.075f, 0.11f, 0.82f);

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        var r = GetPixelAdjustedRect();
        Vector2 center = r.center;
        float radius = Mathf.Min(r.width, r.height) * 0.48f;
        Disk(vh, center, radius, background);
        if (shape == Shape.Shutter)
        {
            Ring(vh, center, radius * .83f, radius * .055f, color);
            Disk(vh, center, radius * .66f, color);
        }
        else if (shape == Shape.Back)
        {
            Line(vh, center + new Vector2(.42f, 0) * radius, center + new Vector2(-.4f, 0) * radius, radius * .075f);
            Line(vh, center + new Vector2(-.4f, 0) * radius, center + new Vector2(-.03f, .36f) * radius, radius * .075f);
            Line(vh, center + new Vector2(-.4f, 0) * radius, center + new Vector2(-.03f, -.36f) * radius, radius * .075f);
        }
        else if (shape == Shape.Close)
        {
            Line(vh, center + new Vector2(-.3f, -.3f) * radius, center + new Vector2(.3f, .3f) * radius, radius * .075f);
            Line(vh, center + new Vector2(-.3f, .3f) * radius, center + new Vector2(.3f, -.3f) * radius, radius * .075f);
        }
        else
        {
            for (int side = 0; side < 2; side++)
            {
                float offset = side * Mathf.PI;
                for (int i = 0; i < 18; i++)
                {
                    float a = offset + .2f + i * .12f, b = a + .12f;
                    Line(vh, center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius * .47f,
                        center + new Vector2(Mathf.Cos(b), Mathf.Sin(b)) * radius * .47f, radius * .065f);
                }
                float end = offset + .2f;
                Vector2 tip = center + new Vector2(Mathf.Cos(end), Mathf.Sin(end)) * radius * .47f;
                Line(vh, tip, tip + new Vector2(-.26f, -.02f) * radius * (side == 0 ? 1 : -1), radius * .065f);
                Line(vh, tip, tip + new Vector2(-.03f, .26f) * radius * (side == 0 ? 1 : -1), radius * .065f);
            }
        }
    }

    void Line(VertexHelper vh, Vector2 a, Vector2 b, float width)
    {
        Vector2 n = new Vector2(-(b - a).y, (b - a).x).normalized * width * .5f;
        int i = vh.currentVertCount;
        vh.AddVert(a - n, color, Vector2.zero); vh.AddVert(a + n, color, Vector2.zero);
        vh.AddVert(b + n, color, Vector2.zero); vh.AddVert(b - n, color, Vector2.zero);
        vh.AddTriangle(i, i + 1, i + 2); vh.AddTriangle(i, i + 2, i + 3);
    }
    static void Disk(VertexHelper vh, Vector2 center, float radius, Color tint)
    {
        int first = vh.currentVertCount;
        vh.AddVert(center, tint, Vector2.zero);
        for (int i = 0; i <= 64; i++)
        {
            float a = i * Mathf.PI * 2 / 64;
            vh.AddVert(center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius, tint, Vector2.zero);
            if (i > 0) vh.AddTriangle(first, first + i, first + i + 1);
        }
    }
    static void Ring(VertexHelper vh, Vector2 center, float radius, float width, Color tint)
    {
        int first = vh.currentVertCount;
        for (int i = 0; i <= 64; i++)
        {
            float a = i * Mathf.PI * 2 / 64;
            Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            vh.AddVert(center + dir * (radius - width / 2), tint, Vector2.zero);
            vh.AddVert(center + dir * (radius + width / 2), tint, Vector2.zero);
            if (i > 0) { int k = first + i * 2; vh.AddTriangle(k - 2, k - 1, k); vh.AddTriangle(k - 1, k + 1, k); }
        }
    }
}
