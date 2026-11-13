#region

using System;
using System.Collections.Generic;
using UnityEngine;

#endregion

[CreateAssetMenu(fileName = "LevelsListConfig", menuName = "Configs/Gameplay/LevelsListConfig", order = 0)]
public class LevelsListConfig : ScriptableObject
{
    [SerializeField] private List<LevelConfig> _levels;

    public IReadOnlyList<LevelConfig> Levels => _levels;

    public LevelConfig GetLevelConfig(int levelNumber)
    {
        if (levelNumber >= _levels.Count || levelNumber < 0)
            throw new ArgumentOutOfRangeException($"level number {levelNumber} is out of range");

        return _levels[levelNumber - 1];
    }
}