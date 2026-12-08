namespace LinoriaLib.Core;

/// <summary>
/// Simple immutable RGB color with HSV helpers, matching the Lua Color3 API surface.
/// </summary>
public readonly struct Color3 : IEquatable<Color3>
{
    public float R { get; }
    public float G { get; }
    public float B { get; }

    public Color3(float r, float g, float b)
    {
        R = Math.Clamp(r, 0f, 1f);
        G = Math.Clamp(g, 0f, 1f);
        B = Math.Clamp(b, 0f, 1f);
    }

    public static Color3 FromRGB(int r, int g, int b) =>
        new(r / 255f, g / 255f, b / 255f);

    public static Color3 FromHex(string hex)
    {
        hex = hex.TrimStart('#');
        if (hex.Length == 6 &&
            int.TryParse(hex[..2], System.Globalization.NumberStyles.HexNumber, null, out int r) &&
            int.TryParse(hex[2..4], System.Globalization.NumberStyles.HexNumber, null, out int g) &&
            int.TryParse(hex[4..6], System.Globalization.NumberStyles.HexNumber, null, out int b))
        {
            return FromRGB(r, g, b);
        }
        return new Color3(1, 1, 1);
    }

    public static Color3 FromHSV(float h, float s, float v)
    {
        h = h % 1f;
        if (h < 0) h += 1f;
        s = Math.Clamp(s, 0f, 1f);
        v = Math.Clamp(v, 0f, 1f);

        float c = v * s;
        float x = c * (1 - Math.Abs((h * 6) % 2 - 1));
        float m = v - c;

        float r, g, b;
        if (h < 1f / 6f)      { r = c; g = x; b = 0; }
        else if (h < 2f / 6f) { r = x; g = c; b = 0; }
        else if (h < 3f / 6f) { r = 0; g = c; b = x; }
        else if (h < 4f / 6f) { r = 0; g = x; b = c; }
        else if (h < 5f / 6f) { r = x; g = 0; b = c; }
        else                  { r = c; g = 0; b = x; }

        return new Color3(r + m, g + m, b + m);
    }

    public (float H, float S, float V) ToHSV()
    {
        float max = Math.Max(R, Math.Max(G, B));
        float min = Math.Min(R, Math.Min(G, B));
        float delta = max - min;

        float h = 0;
        if (delta > 0)
        {
            if (max == R)      h = ((G - B) / delta) % 6f;
            else if (max == G) h = (B - R) / delta + 2f;
            else               h = (R - G) / delta + 4f;
            h /= 6f;
            if (h < 0) h += 1f;
        }

        float s = max == 0 ? 0 : delta / max;
        return (h, s, max);
    }

    public string ToHex() =>
        $"#{(int)(R * 255):X2}{(int)(G * 255):X2}{(int)(B * 255):X2}";

    public Color3 Darker(float factor = 1.5f)
    {
        var (h, s, v) = ToHSV();
        return FromHSV(h, s, v / factor);
    }

    public bool Equals(Color3 other) =>
        Math.Abs(R - other.R) < 1e-5 &&
        Math.Abs(G - other.G) < 1e-5 &&
        Math.Abs(B - other.B) < 1e-5;

    public override bool Equals(object? obj) => obj is Color3 c && Equals(c);
    public override int GetHashCode() => HashCode.Combine(R, G, B);
    public override string ToString() => ToHex();

    public static bool operator ==(Color3 a, Color3 b) => a.Equals(b);
    public static bool operator !=(Color3 a, Color3 b) => !a.Equals(b);

    public static readonly Color3 Black = new(0, 0, 0);
    public static readonly Color3 White = new(1, 1, 1);
}
