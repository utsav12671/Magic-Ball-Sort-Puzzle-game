// /*
// Created by Darsan
// */

using UnityEngine;

public partial class SleekLevelGenerator : ScriptableObject
{
    [SerializeField] private Vector2Int Sleek_Target_SwapRange;
    [SerializeField] private Vector2Int Sleek_Target_GroupRange;
    [SerializeField] private Vector2Int Sleek_Extra_HolderRange;
    [SerializeField] private int Sleek_Target_LevelCount;

}

public partial class SleekLevelGenerator
{
    public const string TARGET_SWAP_RANGE = nameof(Sleek_Target_SwapRange);
    public const string TARGET_GROUP_RANGE = nameof(Sleek_Target_GroupRange);
    public const string EXTRA_HOLDER_RANGE = nameof(Sleek_Extra_HolderRange);
    public const string TARGET_LEVEL_COUNT = nameof(Sleek_Target_LevelCount);
}