using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Static class responsible for recognizing gestures based on 2D point input.
/// </summary>
public static class GestureRecognizer
{
    /// Main entry: recognize gesture type from list of points.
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

        if (IsVShape(normalized))
            return GestureType.VShape;

        return GestureType.None;
    }
    /// Normalize points to center (0,0) and scale to consistent size.
    static List<Vector2> Normalize(List<Vector2> points)
    {
        List<Vector2> result = new List<Vector2>();

        Vector2 min = points[0];
        Vector2 max = points[0];

        foreach (var p in points)
        {
            min = Vector2.Min(min, p);
            max = Vector2.Max(max, p);
        }

        Vector2 center = (min + max) * 0.5f;
        float size = Mathf.Max(max.x - min.x, max.y - min.y);

        if (size < 0.001f) size = 0.001f;

        foreach (var p in points)
        {
            result.Add((p - center) / size);
        }

        return result;
    }
    /// Check if gesture is a horizontal line.
    static bool IsHorizontalLine(List<Vector2> points)
    {
        Vector2 start = points[0];
        Vector2 end = points[points.Count - 1];

        float deltaX = Mathf.Abs(end.x - start.x);
        float deltaY = Mathf.Abs(end.y - start.y);

        return deltaX > 0.6f && deltaY < 0.2f;
    }
    /// Check if gesture is a vertical line.
    static bool IsVerticalLine(List<Vector2> points)
    {
        Vector2 start = points[0];
        Vector2 end = points[points.Count - 1];

        float deltaX = Mathf.Abs(end.x - start.x);
        float deltaY = Mathf.Abs(end.y - start.y);

        return deltaY > 0.6f && deltaX < 0.2f;
    }
    /// Check if gesture is a V shape.
    static bool IsVShape(List<Vector2> points)
    {
        int mid = points.Count / 2;

        Vector2 start = points[0];
        Vector2 middle = points[mid];
        Vector2 end = points[points.Count - 1];

        bool leftToBottom = middle.y < start.y && Mathf.Abs(middle.x - start.x) > 0.1f;
        bool bottomToRight = end.y > middle.y && Mathf.Abs(end.x - middle.x) > 0.1f;

        return leftToBottom && bottomToRight;
    }
    /// Check if gesture is a circle.
    static bool IsCircle(List<Vector2> points)
    {
        Vector2 center = Vector2.zero;
        foreach (var p in points)
            center += p;
        center /= points.Count;

        float avgRadius = 0f;
        foreach (var p in points)
            avgRadius += Vector2.Distance(center, p);
        avgRadius /= points.Count;

        float variance = 0f;
        foreach (var p in points)
        {
            float d = Vector2.Distance(center, p);
            variance += Mathf.Abs(d - avgRadius);
        }
        variance /= points.Count;
        // Check start and end are close (closed shape)
        float startEndDistance = Vector2.Distance(points[0], points[points.Count - 1]);

        return avgRadius > 0.15f && variance < 0.12f && startEndDistance < 0.3f;
    }
}