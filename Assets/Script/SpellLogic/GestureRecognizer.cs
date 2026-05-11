using System.Collections.Generic;
using UnityEngine;

public static class GestureRecognizer
{
    // Main recognition entry point
    public static GestureType Recognize(List<Vector2> points)
    {
        if (points == null || points.Count < 5)
            return GestureType.None;

        List<Vector2> normalized = Normalize(points);

        if (IsCircle(normalized))
            return GestureType.Circle;

        if (IsHorizontalLine(normalized))
            return GestureType.HorizontalLine;

        if (IsVerticalLine(normalized))
            return GestureType.VerticalLine;

        if (IsWShape(normalized))
            return GestureType.WShape;

        if (IsUpsideDownU(normalized))
            return GestureType.UpsideDownU;

        return GestureType.None;
    }

    // Normalize gesture points into a consistent size and center
    static List<Vector2> Normalize(List<Vector2> points)
    {
        List<Vector2> result = new List<Vector2>();

        Vector2 min = points[0];
        Vector2 max = points[0];

        foreach (Vector2 p in points)
        {
            min = Vector2.Min(min, p);
            max = Vector2.Max(max, p);
        }

        Vector2 center = (min + max) * 0.5f;
        float size = Mathf.Max(max.x - min.x, max.y - min.y);

        if (size < 0.001f)
            size = 0.001f;

        foreach (Vector2 p in points)
        {
            result.Add((p - center) / size);
        }

        return result;
    }

    // Detect circle gesture
    static bool IsCircle(List<Vector2> points)
    {
        Vector2 center = Vector2.zero;

        foreach (Vector2 p in points)
            center += p;

        center /= points.Count;

        float avgRadius = 0f;

        foreach (Vector2 p in points)
            avgRadius += Vector2.Distance(center, p);

        avgRadius /= points.Count;

        float variance = 0f;

        foreach (Vector2 p in points)
        {
            float distance = Vector2.Distance(center, p);
            variance += Mathf.Abs(distance - avgRadius);
        }

        variance /= points.Count;

        float startEndDistance = Vector2.Distance(points[0], points[points.Count - 1]);

        return avgRadius > 0.12f && variance < 0.16f && startEndDistance < 0.45f;
    }

    // Detect horizontal line gesture
    static bool IsHorizontalLine(List<Vector2> points)
    {
        Vector2 start = points[0];
        Vector2 end = points[points.Count - 1];

        float deltaX = Mathf.Abs(end.x - start.x);
        float deltaY = Mathf.Abs(end.y - start.y);

        return deltaX > 0.5f && deltaY < 0.3f;
    }

    // Detect vertical line gesture
    static bool IsVerticalLine(List<Vector2> points)
    {
        Vector2 start = points[0];
        Vector2 end = points[points.Count - 1];

        float deltaX = Mathf.Abs(end.x - start.x);
        float deltaY = Mathf.Abs(end.y - start.y);

        return deltaY > 0.5f && deltaX < 0.3f;
    }

    // Detect W gesture
    static bool IsWShape(List<Vector2> points)
    {
        if (points.Count < 8)
            return false;

        int quarter = points.Count / 4;

        Vector2 p0 = points[0];
        Vector2 p1 = points[quarter];
        Vector2 p2 = points[quarter * 2];
        Vector2 p3 = points[quarter * 3];
        Vector2 p4 = points[points.Count - 1];

        bool firstDown = p1.y < p0.y - 0.1f;
        bool firstUp = p2.y > p1.y + 0.1f;
        bool secondDown = p3.y < p2.y - 0.1f;
        bool secondUp = p4.y > p3.y + 0.1f;

        float width = Mathf.Abs(p4.x - p0.x);

        return firstDown && firstUp && secondDown && secondUp && width > 0.3f;
    }

    // Detect upside-down U gesture
    static bool IsUpsideDownU(List<Vector2> points)
    {
        if (points.Count < 8)
            return false;

        Vector2 start = points[0];
        Vector2 end = points[points.Count - 1];
        Vector2 middle = points[points.Count / 2];

        bool startLow = start.y < middle.y - 0.15f;
        bool endLow = end.y < middle.y - 0.15f;
        bool middleHigh = middle.y > start.y && middle.y > end.y;

        float width = Mathf.Abs(end.x - start.x);

        return startLow && endLow && middleHigh && width > 0.3f;
    }
}