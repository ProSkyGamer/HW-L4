#region

using System;
using System.Collections.Generic;
using System.Linq;
using Runtime.Meta.Features.Wallet;
using UnityEngine;

#endregion

namespace Runtime.Configs.Meta
{
    [CreateAssetMenu(fileName = "CurrencyIconConfig", menuName = "Configs/Meta/Wallet/CurrencyIconConfig", order = 0)]
    public class CurrencyIconConfig : ScriptableObject
    {
        [Serializable]
        private class CurrencyConfig
        {
            [field: SerializeField] public CurrencyTypes CurrencyType { get; private set; }
            [field: SerializeField] public Sprite Sprite { get; private set; }
        }

        [SerializeField] private List<CurrencyConfig> _currencyConfigs = new();

        public Sprite GetSpriteFor(CurrencyTypes currencyType)
        {
            return _currencyConfigs.First(config => config.CurrencyType == currencyType).Sprite;
        }
    }
}