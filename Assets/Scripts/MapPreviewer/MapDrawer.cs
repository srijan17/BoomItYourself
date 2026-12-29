using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;
using System;

public class MapDrawer : MonoBehaviour
{
    //Offset for drawing the map elements
    public float offsetX;
    public float offsetY;

    public float maxWidth;
    public float maxHeight;

    public Vector2 minPosition;
    public Vector2 maxPosition;

    public string mapName;
    
    public Image mapPointPrefab;
    public Image routePrefab;

    [Serializable]
    public struct TargetSprite
    {
        // Match the targetType name (including enum names).
        public string targetType;
        public Sprite sprite;
    }

    public List<TargetSprite> targetSprites = new List<TargetSprite>();
    public Vector2 targetIconSize = new Vector2(4, 4);
    private Sprite startFlag, exitFlag, bombFlag;

    public void SetSurveyFlags(Sprite start, Sprite exit, Sprite bomb)
    {
        startFlag = start;
        exitFlag = exit;
        bombFlag = bomb;
    }

    // A shallow side view keeps floors separate and shows turns into the room.
    private float bottom, top;

    private Vector2 Project(Vector3 p)
    {
        // Fan depth inward from both floors so routes on the far wall stay distinct.
        float floor = top - bottom < 1f ? 0 : Mathf.InverseLerp(bottom, top, p.y);
        return new Vector2(p.x - .25f * p.z, p.y + Mathf.Lerp(.29f, -.37f, floor) * p.z);
    }

    private readonly List<Junction> junctions = new();
    private readonly List<Rect> occupied = new();
    private readonly List<(Vector2 start, Vector2 end, float seconds)> paths = new();

    public void ClearCanvas()
    {
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
        mapName = "";
    }

    public void CalibrateMap(List<Junction> starts)
    {
        junctions.Clear();
        var visited = new HashSet<Junction>();
        var queue = new Queue<Junction>(starts);
        minPosition = Vector2.positiveInfinity;
        maxPosition = Vector2.negativeInfinity;
        while (queue.Count > 0)
        {
            var junction = queue.Dequeue();
            if (!junction || !visited.Add(junction))
                continue;

            junctions.Add(junction);
            foreach (var route in junction.GetNextJunctions())
                queue.Enqueue(route.nextJunction);
        }
        bottom = junctions.Min(j => j.transform.position.y);
        top = junctions.Max(j => j.transform.position.y);
        foreach (var junction in junctions)
        {
            var point = Project(junction.transform.position);
            minPosition = Vector2.Min(minPosition, point);
            maxPosition = Vector2.Max(maxPosition, point);
        }
    }

    private Vector2 Position(Component item)
    {
        var p = Project(item.transform.position);
        var span = maxPosition - minPosition;
        // Limit vertical stretch on long, shallow dungeons.
        float width = maxWidth - 2 * (offsetX - .45f);
        float height = Mathf.Min(maxHeight - 2 * offsetY, width * span.y / Mathf.Max(.01f, span.x) * 2.75f);
        var center = new Vector2(maxWidth, maxHeight) * .5f;
        var delta = p - (minPosition + maxPosition) * .5f;
        return center + new Vector2(width * delta.x / Mathf.Max(.01f, span.x),
            height * delta.y / Mathf.Max(.01f, span.y));
    }

    private Image Stamp(string title, Vector2 point, Vector2 size, Sprite sprite = null)
    {
        var image = new GameObject(title, typeof(Image)).GetComponent<Image>();
        image.sprite = sprite;
        image.raycastTarget = false;
        var rect = image.rectTransform;
        rect.SetParent(transform, false);
        rect.anchorMin = rect.anchorMax = Vector2.zero;
        rect.anchoredPosition = point;
        rect.sizeDelta = size;
        return image;
    }

    private static readonly Color ink = new Color32(56, 39, 56, 255);
    private static readonly Color paper = new Color32(255, 241, 205, 255);

    private void Stroke(Vector2 a, Vector2 b, float thickness, Color color, bool route)
    {
        var line = route ? Instantiate(routePrefab, transform) :
            Stamp("Guide", a, Vector2.one);
        line.color = color;
        line.raycastTarget = false;
        var rect = line.rectTransform;
        rect.anchorMin = rect.anchorMax = Vector2.zero;
        rect.pivot = new Vector2(0, .5f);
        rect.anchoredPosition = a;
        var delta = b - a;
        rect.sizeDelta = new Vector2(delta.magnitude, thickness);
        rect.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
        if (!route)
            rect.SetAsFirstSibling();
    }

    private static Rect BoundsAt(Vector2 point, Vector2 size) => new Rect(point - size * .5f, size);

    private bool Available(Vector2 point, Vector2 size)
    {
        var box = BoundsAt(point, size + Vector2.one * .16f);
        if (box.xMin < .55f || box.yMin < 0 || box.xMax > maxWidth - .55f || box.yMax > maxHeight)
            return false;
        foreach (var used in occupied)
            if (box.Overlaps(used))
                return false;
        return true;
    }

    // Search the segment first. For short or crowded paths use a nearby callout.
    private Vector2 Place(Vector2 anchor, Vector2 size, Vector2 along)
    {
        if (along != Vector2.zero)
        {
            foreach (float shift in new[] { 0f, -.12f, .12f, -.24f, .24f })
            {
                var point = anchor + along * shift;
                if (Available(point, size))
                    return Reserve(point, size);
            }
        }

        for (float radius = .45f; radius < maxWidth + maxHeight; radius += .15f)
        {
            for (int i = 0; i < 16; i++)
            {
                float angle = i * Mathf.PI / 8;
                var point = anchor + new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * radius;
                if (!Available(point, size) || CrossesPath(point, size))
                    continue;
                Stroke(anchor, point, .045f, ink, false);
                return Reserve(point, size);
            }
        }
        Debug.LogWarning("Survey has no free label space.", this);
        return anchor;
    }

    private bool CrossesPath(Vector2 point, Vector2 size)
    {
        var box = new Bounds(point, new Vector3(size.x + .1f, size.y + .1f, 1));
        foreach (var path in paths)
        {
            var direction = path.end - path.start;
            if (box.IntersectRay(new Ray(path.start, direction), out float distance) && distance <= direction.magnitude)
                return true;
        }
        return false;
    }

    private Vector2 Reserve(Vector2 point, Vector2 size)
    {
        occupied.Add(BoundsAt(point, size));
        return point;
    }

    private void DrawTime(Vector2 start, Vector2 end, float seconds)
    {
        string value = seconds.ToString("0.##");
        var size = new Vector2(.62f * value.Length + .42f, 1.15f);
        var point = Place((start + end) * .5f, size, end - start);
        var badge = Stamp("Route Time", point, size, null);
        badge.color = ink;
        var label = new GameObject("Seconds", typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        label.transform.SetParent(badge.transform, false);
        label.rectTransform.sizeDelta = size;
        label.font = TMP_Settings.defaultFontAsset;
        label.fontSize = .95f;
        label.fontStyle = FontStyles.Bold;
        label.alignment = TextAlignmentOptions.Center;
        label.color = paper;
        label.raycastTarget = false;
        label.text = value;
    }

    private void Flag(Sprite sprite, Vector2 anchor)
    {
        if (!sprite)
            return;
        var size = new Vector2(1.85f, 1.85f * sprite.rect.height / sprite.rect.width);
        Stamp(sprite.name, Place(anchor, size, Vector2.zero), size, sprite);
    }

    private HashSet<Junction> BuildPaths(List<Junction> starts, List<ITarget> targets)
    {
        var stops = new HashSet<Junction>(starts);
        var incoming = junctions.ToDictionary(j => j, j => 0);
        foreach (var j in junctions)
            foreach (var edge in j.GetNextJunctions())
                if (edge.nextJunction)
                    incoming[edge.nextJunction]++;

        foreach (var j in junctions)
            if (incoming[j] != 1 || j.GetNextJunctions().Count != 1)
                stops.Add(j);

        foreach (var target in targets)
        {
            if (target is DoorTarget door && door.sourceJunction)
                stops.Add(door.sourceJunction);
            else
                stops.Add(Nearest(target));
        }

        var dungeon = starts[0].GetComponentInParent<DungeonRoot>();
        if (dungeon)
            foreach (var exit in dungeon.GetComponentsInChildren<EscapeCheck>())
                stops.Add(Nearest(exit));

        // Keep both ends of a change in travel mode, even on a single corridor.
        foreach (var j in junctions)
            foreach (var edge in j.GetNextJunctions())
                if (edge.nextJunction && edge.nextJunction.GetNextJunctions().Any(e => e.routeType != edge.routeType))
                    stops.Add(edge.nextJunction);

        foreach (var j in junctions.Where(stops.Contains))
        {
            foreach (var edge in j.GetNextJunctions())
            {
                var end = edge.nextJunction;
                float seconds = edge.time;
                while (end && !stops.Contains(end))
                {
                    var next = end.GetNextJunctions()[0];
                    seconds += next.time;
                    end = next.nextJunction;
                }
                if (!end)
                    continue;
                var a = Position(j);
                var b = Position(end);
                paths.Add((a, b, seconds));
                var color = edge.routeType == RouteType.Stairs ?
                    new Color32(31, 93, 108, 255) : new Color32(163, 57, 37, 255);
                Stroke(a, b, .21f, color, true);
            }
        }
        return stops;
    }

    private Junction Nearest(Component item) =>
        junctions.OrderBy(j => (j.transform.position - item.transform.position).sqrMagnitude).First();

    public void DrawMap(List<Junction> starts, IEnumerable<ITarget> targets)
    {
        occupied.Clear();
        paths.Clear();
        var landmarks = targets.Where(t => t != null).Distinct().ToList();
        var stops = BuildPaths(starts, landmarks);
        var bombs = new List<Vector2>();
        foreach (var target in landmarks)
        {
            if (!target)
                continue;
            if (target is PressurePlate plate && plate.mapMarker)
            {
                var marker = Instantiate(plate.mapMarker, transform, false);
                marker.name = "Target: " + plate.targetName;
                marker.anchoredPosition = Reserve(Position(plate), marker.sizeDelta);
                continue;
            }
            var sprite = targetSprites.Find(t => string.Equals(t.targetType,
                target.targetType.ToString(), StringComparison.OrdinalIgnoreCase)).sprite;
            if (!sprite)
                continue;
            var point = Position(target);
            // The illustrated sprites have transparent margins around the central third.
            var center = Reserve(point + Vector2.up * .24f, new Vector2(1.12f, 1.25f));
            var icon = Stamp("Target: " + target.targetName, center, targetIconSize * .78f, sprite);
            icon.preserveAspect = true;
            if (target is BombTarget)
                bombs.Add(center);
        }

        foreach (var junction in stops)
        {
            var point = Position(junction);
            if (occupied.Any(rect => rect.Contains(point)))
                continue;
            Reserve(point, Vector2.one * .36f);
            var dot = Stamp(junction.name, point, Vector2.one * .32f);
            dot.color = ink;
            dot.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
        }

        foreach (var path in paths.OrderBy(p => (p.end - p.start).sqrMagnitude))
            DrawTime(path.start, path.end, path.seconds);

        foreach (var bomb in bombs)
            Flag(bombFlag, bomb);
        foreach (var start in starts)
            Flag(startFlag, Position(start));
        var dungeon = starts[0].GetComponentInParent<DungeonRoot>();
        if (dungeon)
            foreach (var exit in dungeon.GetComponentsInChildren<EscapeCheck>())
            {
                var nearest = Nearest(exit);
                Flag(exitFlag, Position(nearest));
            }
    }
}
