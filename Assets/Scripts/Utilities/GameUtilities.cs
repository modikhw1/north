using UnityEngine;

/// <summary>
/// Various utility and helper functions
/// </summary>
public static class GameUtilities
{
    /// <summary>
    /// Remap a value from one range to another
    /// </summary>
    public static float Remap(float value, float fromMin, float fromMax, float toMin, float toMax)
    {
        return (value - fromMin) / (fromMax - fromMin) * (toMax - toMin) + toMin;
    }

    /// <summary>
    /// Check if a layer is in a LayerMask
    /// </summary>
    public static bool IsInLayerMask(int layer, LayerMask layerMask)
    {
        return layerMask == (layerMask | (1 << layer));
    }

    /// <summary>
    /// Get a random point within a circle
    /// </summary>
    public static Vector2 RandomPointInCircle(float radius)
    {
        float angle = Random.Range(0f, Mathf.PI * 2f);
        float r = Mathf.Sqrt(Random.Range(0f, 1f)) * radius;
        return new Vector2(Mathf.Cos(angle) * r, Mathf.Sin(angle) * r);
    }

    /// <summary>
    /// Get a random point on a circle's edge
    /// </summary>
    public static Vector2 RandomPointOnCircle(float radius)
    {
        float angle = Random.Range(0f, Mathf.PI * 2f);
        return new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius);
    }

    /// <summary>
    /// Get a random point within a sphere
    /// </summary>
    public static Vector3 RandomPointInSphere(float radius)
    {
        return Random.insideUnitSphere * radius;
    }

    /// <summary>
    /// Smooth damp for angles
    /// </summary>
    public static float SmoothDampAngle(float current, float target, ref float velocity, float smoothTime)
    {
        return Mathf.SmoothDampAngle(current, target, ref velocity, smoothTime);
    }

    /// <summary>
    /// Check if position is within camera view
    /// </summary>
    public static bool IsVisibleFromCamera(Camera camera, Vector3 position)
    {
        Vector3 viewportPoint = camera.WorldToViewportPoint(position);
        return viewportPoint.x >= 0 && viewportPoint.x <= 1 &&
               viewportPoint.y >= 0 && viewportPoint.y <= 1 &&
               viewportPoint.z > 0;
    }

    /// <summary>
    /// Get the closest point on a line segment
    /// </summary>
    public static Vector3 ClosestPointOnLineSegment(Vector3 point, Vector3 lineStart, Vector3 lineEnd)
    {
        Vector3 lineDirection = lineEnd - lineStart;
        float lineLength = lineDirection.magnitude;
        lineDirection.Normalize();

        float projectedLength = Mathf.Clamp(Vector3.Dot(point - lineStart, lineDirection), 0f, lineLength);
        return lineStart + lineDirection * projectedLength;
    }

    /// <summary>
    /// Format time in seconds to MM:SS or HH:MM:SS
    /// </summary>
    public static string FormatTime(float seconds, bool includeHours = false)
    {
        int hours = Mathf.FloorToInt(seconds / 3600);
        int minutes = Mathf.FloorToInt((seconds % 3600) / 60);
        int secs = Mathf.FloorToInt(seconds % 60);

        if (includeHours || hours > 0)
            return $"{hours:00}:{minutes:00}:{secs:00}";
        else
            return $"{minutes:00}:{secs:00}";
    }

    /// <summary>
    /// Format large numbers with K, M, B suffixes
    /// </summary>
    public static string FormatNumber(long number)
    {
        if (number >= 1000000000)
            return (number / 1000000000f).ToString("F1") + "B";
        if (number >= 1000000)
            return (number / 1000000f).ToString("F1") + "M";
        if (number >= 1000)
            return (number / 1000f).ToString("F1") + "K";
        return number.ToString();
    }

    /// <summary>
    /// Shuffle an array in place
    /// </summary>
    public static void Shuffle<T>(T[] array)
    {
        for (int i = array.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            T temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }
    }

    /// <summary>
    /// Get a weighted random index
    /// </summary>
    public static int WeightedRandom(float[] weights)
    {
        float total = 0f;
        foreach (float weight in weights)
            total += weight;

        float random = Random.Range(0f, total);
        float cumulative = 0f;

        for (int i = 0; i < weights.Length; i++)
        {
            cumulative += weights[i];
            if (random < cumulative)
                return i;
        }

        return weights.Length - 1;
    }

    /// <summary>
    /// Ease in out quad
    /// </summary>
    public static float EaseInOutQuad(float t)
    {
        return t < 0.5f ? 2f * t * t : 1f - Mathf.Pow(-2f * t + 2f, 2f) / 2f;
    }

    /// <summary>
    /// Ease out elastic
    /// </summary>
    public static float EaseOutElastic(float t)
    {
        const float c4 = (2f * Mathf.PI) / 3f;

        return t == 0 ? 0 : t == 1 ? 1 : Mathf.Pow(2f, -10f * t) * Mathf.Sin((t * 10f - 0.75f) * c4) + 1f;
    }

    /// <summary>
    /// Ease out bounce
    /// </summary>
    public static float EaseOutBounce(float t)
    {
        const float n1 = 7.5625f;
        const float d1 = 2.75f;

        if (t < 1f / d1)
            return n1 * t * t;
        else if (t < 2f / d1)
            return n1 * (t -= 1.5f / d1) * t + 0.75f;
        else if (t < 2.5f / d1)
            return n1 * (t -= 2.25f / d1) * t + 0.9375f;
        else
            return n1 * (t -= 2.625f / d1) * t + 0.984375f;
    }
}

/// <summary>
/// Extension methods for common types
/// </summary>
public static class GameExtensions
{
    /// <summary>
    /// Set the X component of a Vector3
    /// </summary>
    public static Vector3 WithX(this Vector3 v, float x)
    {
        return new Vector3(x, v.y, v.z);
    }

    /// <summary>
    /// Set the Y component of a Vector3
    /// </summary>
    public static Vector3 WithY(this Vector3 v, float y)
    {
        return new Vector3(v.x, y, v.z);
    }

    /// <summary>
    /// Set the Z component of a Vector3
    /// </summary>
    public static Vector3 WithZ(this Vector3 v, float z)
    {
        return new Vector3(v.x, v.y, z);
    }

    /// <summary>
    /// Get the flat (XZ) distance between two Vector3s
    /// </summary>
    public static float FlatDistance(this Vector3 a, Vector3 b)
    {
        return Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));
    }

    /// <summary>
    /// Convert Vector3 to Vector2 (XZ plane)
    /// </summary>
    public static Vector2 ToVector2XZ(this Vector3 v)
    {
        return new Vector2(v.x, v.z);
    }

    /// <summary>
    /// Convert Vector2 to Vector3 (on XZ plane)
    /// </summary>
    public static Vector3 ToVector3XZ(this Vector2 v, float y = 0f)
    {
        return new Vector3(v.x, y, v.y);
    }

    /// <summary>
    /// Check if a Transform is facing another position
    /// </summary>
    public static bool IsFacing(this Transform transform, Vector3 position, float threshold = 0.5f)
    {
        Vector3 direction = (position - transform.position).normalized;
        return Vector3.Dot(transform.forward, direction) > threshold;
    }

    /// <summary>
    /// Get a random element from an array
    /// </summary>
    public static T GetRandom<T>(this T[] array)
    {
        if (array == null || array.Length == 0)
            return default(T);
        return array[Random.Range(0, array.Length)];
    }

    /// <summary>
    /// Get a random element from a list
    /// </summary>
    public static T GetRandom<T>(this System.Collections.Generic.List<T> list)
    {
        if (list == null || list.Count == 0)
            return default(T);
        return list[Random.Range(0, list.Count)];
    }
}
