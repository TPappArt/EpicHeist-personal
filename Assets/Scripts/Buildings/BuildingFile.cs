using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

/// <summary>Reads the files written by Tools/Models/buildings.py: one thing per line, words split by spaces.</summary>
public static class BuildingFile
{
    public class Line
    {
        private readonly string[] words;

        public Line(string text)
        {
            words = text.Trim().Split(' ');
        }

        public string Kind { get { return words[0]; } }
        public int Count { get { return words.Length - 1; } }

        public string Text(int index)
        {
            return words[index + 1];
        }

        public string Rest(int index)
        {
            return string.Join(" ", words, index + 1, words.Length - index - 1);
        }

        public float Float(int index)
        {
            return float.Parse(Text(index), CultureInfo.InvariantCulture);
        }

        public int Int(int index)
        {
            return int.Parse(Text(index), CultureInfo.InvariantCulture);
        }

        public Vector3 Vector(int index)
        {
            return new Vector3(Float(index), Float(index + 1), Float(index + 2));
        }
    }

    public static List<Line> Read(string name)
    {
        List<Line> lines = new List<Line>();

        foreach (string text in Resources.Load<TextAsset>("Buildings/" + name).text.Split('\n'))
        {
            if (text.Trim().Length > 0)
                lines.Add(new Line(text));
        }

        return lines;
    }

    /// <summary>Handles the two kinds of line that every place has: "box" and "prop".</summary>
    public static GameObject Place(Line line, Transform parent)
    {
        if (line.Kind == "prop")
        {
            GameObject prop = ModelLibrary.Prop(line.Text(0), parent);
            prop.transform.localPosition = line.Vector(1);
            prop.transform.localRotation = Quaternion.Euler(0f, line.Float(4), 0f);
            Vector3 size = line.Vector(5);

            if (size.x > 0f)
            {
                BoxCollider collider = prop.AddComponent<BoxCollider>();
                collider.size = size;
                collider.center = Vector3.up * size.y / 2f;
            }

            return prop;
        }

        // Last word: 0 is only seen, 1 is also solid, 2 is solid but not seen.
        int solid = line.Int(7);
        GameObject box = ModelLibrary.Box(parent, line.Vector(0), line.Vector(3), ModelLibrary.ParseColor(line.Text(6)), solid > 0);

        if (solid == 2)
            Object.DestroyImmediate(box.GetComponent<MeshRenderer>());

        return box;
    }
}
