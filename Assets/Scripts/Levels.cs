using UnityEngine;

// One battle's setup. Every level uses the same 6x8 board and the same battle scene;
// what changes is the enemy count, their formation and their stats.
public struct LevelDef
{
    public string Id;            // telemetry id, e.g. "battle_02"
    public string Name;          // shown in the banner
    public Vector2Int[] Players;
    public Vector2Int[] Enemies;
    public int EnemyHpBonus;     // added to the Unit prefab's maxHp (5)
    public int EnemyAtkBonus;    // added to the Unit prefab's atk (2)
}

// The level list and the player's place in it (saved, so progress survives a restart).
public static class Levels
{
    const string Key = "level";

    public static readonly LevelDef[] All =
    {
        new LevelDef
        {
            Id = "battle_01", Name = "Skirmish",
            Players = new[] { new Vector2Int(1, 0), new Vector2Int(2, 1), new Vector2Int(4, 0) },
            Enemies = new[] { new Vector2Int(1, 7), new Vector2Int(3, 6), new Vector2Int(4, 7) },
            EnemyHpBonus = 0, EnemyAtkBonus = 0,
        },
        new LevelDef
        {
            Id = "battle_02", Name = "Flanked",
            Players = new[] { new Vector2Int(2, 0), new Vector2Int(3, 1), new Vector2Int(4, 0) },
            Enemies = new[] { new Vector2Int(0, 5), new Vector2Int(2, 7), new Vector2Int(3, 7), new Vector2Int(5, 5) },
            EnemyHpBonus = 1, EnemyAtkBonus = 0,
        },
        new LevelDef
        {
            Id = "battle_03", Name = "Last Stand",
            Players = new[] { new Vector2Int(1, 1), new Vector2Int(2, 0), new Vector2Int(4, 1) },
            Enemies = new[] { new Vector2Int(0, 7), new Vector2Int(1, 6), new Vector2Int(3, 7), new Vector2Int(4, 6), new Vector2Int(5, 7) },
            EnemyHpBonus = 1, EnemyAtkBonus = 1,
        },
    };

    public static int Count => All.Length;

    // Zero-based index of the level the next battle loads.
    public static int Index
    {
        get => Mathf.Clamp(PlayerPrefs.GetInt(Key, 0), 0, All.Length - 1);
        set { PlayerPrefs.SetInt(Key, Mathf.Clamp(value, 0, All.Length - 1)); PlayerPrefs.Save(); }
    }

    public static LevelDef Current => All[Index];
    public static bool IsLast => Index == All.Length - 1;
}
