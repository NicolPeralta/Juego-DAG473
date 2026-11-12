using System;
using System.Collections.Generic;
using UnityEngine;

// Only this key belongs to progression; audio preferences are kept separately.
public static class GameProgress
{
    public const string SaveKey = "DAG473.Progress.v1";
    [Serializable] public class Record
    {
        public string name;
        public int points;
        public string mode;
        public long timestamp;
    }
    [Serializable] class Data
    {
        public bool arcadeUnlocked;
        public List<Record> records = new List<Record>();
    }
    static Data Read()
    {
        try
        {
            var data = JsonUtility.FromJson<Data>(PlayerPrefs.GetString(SaveKey, "")) ?? new Data();
            if (data.records == null) data.records = new List<Record>();
            data.records.RemoveAll(r => r == null);
            return data;
        }
        catch (ArgumentException) { return new Data(); }
    }
    static void Write(Data data)
    {
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }
    public static bool ArcadeUnlocked => Read().arcadeUnlocked;
    public static bool UnlockForScore(int score)
    {
        if (score <= 50) return false;
        return UnlockArcade();
    }
    public static bool UnlockArcade()
    {
        var data = Read();
        if (data.arcadeUnlocked) return false;
        data.arcadeUnlocked = true;
        Write(data);
        return true;
    }
    public static List<Record> TopFive() => Read().records;
    public static void SaveScore(string name, int points, string mode)
    {
        name = (name ?? "").Trim().Replace("\n", " ").Replace("\r", " ");
        if (name.Length == 0) throw new ArgumentException("Escribe tu nombre.");
        if (name.Length > 20) name = name.Substring(0, 20);
        var data = Read();
        data.arcadeUnlocked |= points > 50;
        data.records.Add(new Record { name = name, points = Mathf.Max(0, points), mode = mode, timestamp = DateTime.UtcNow.Ticks });
        data.records.Sort((a, b) => a.points != b.points ? b.points.CompareTo(a.points) : a.timestamp.CompareTo(b.timestamp));
        if (data.records.Count > 5) data.records.RemoveRange(5, data.records.Count - 5);
        Write(data);
    }
    public static void ClearRecords()
    {
        var data = Read();
        data.records.Clear();
        data.arcadeUnlocked = false;
        Write(data);
    }
}
