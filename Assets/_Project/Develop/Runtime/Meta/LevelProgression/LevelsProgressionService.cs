#region

using System.Collections.Generic;
using Runtime.Utilities.DataManager;
using Runtime.Utilities.DataManager.DataProviders;

#endregion

namespace Runtime.Meta.LevelProgression
{
    public class LevelsProgressionService : IDataReader<PlayerData>, IDataWriter<PlayerData>
    {
        private readonly List<int> _completedLevels = new();

        private const int FirstLevel = 1;

        public LevelsProgressionService(PlayerDataProvider playerDataProvider)
        {
            playerDataProvider.RegisterReader(this);
            playerDataProvider.RegisterWriter(this);
        }

        public void AddCompletedLevel(int level)
        {
            if (IsLeveLCompleted(level))
                return;

            _completedLevels.Add(level);
        }

        public bool IsLeveLCompleted(int levelNumber)
        {
            return _completedLevels.Contains(levelNumber);
        }

        public bool CanPlay(int levelNumber)
        {
            return levelNumber == FirstLevel || IsPreviousLevelCompleted(levelNumber);
        }

        private bool IsPreviousLevelCompleted(int levelNumber)
        {
            return IsLeveLCompleted(levelNumber - 1);
        }

        public void ReadFrom(PlayerData data)
        {
            _completedLevels.Clear();
            _completedLevels.AddRange(data.CompletedLevels);
        }

        public void WriteTo(PlayerData data)
        {
            data.CompletedLevels.Clear();
            data.CompletedLevels.AddRange(_completedLevels);
        }
    }
}