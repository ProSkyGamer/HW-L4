#region

using System.Collections.Generic;
using Runtime.Meta.Features.Wallet;

#endregion

namespace Runtime.Utilities.DataManager
{
    public class PlayerData : ISaveData
    {
        public Dictionary<CurrencyTypes, int> WalletData;
        public List<int> CompletedLevels;
    }
}