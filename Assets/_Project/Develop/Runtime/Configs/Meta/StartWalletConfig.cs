#region

using System;
using System.Collections.Generic;
using System.Linq;
using Runtime.Meta.Features.Wallet;
using UnityEngine;

#endregion

[CreateAssetMenu(fileName = "StartWalletConfig", menuName = "Configs/Meta/Wallet/StartWalletConfig", order = 0)]
public class StartWalletConfig : ScriptableObject
{
    [Serializable]
    private class CurrencyConfig
    {
        [field: SerializeField] public CurrencyTypes CurrencyType { get; set; }
        [field: SerializeField] public int Value { get; set; }
    }

    [SerializeField] private List<CurrencyConfig> _currencyConfigs = new();

    public int GetValueFor(CurrencyTypes currencyType)
    {
        return _currencyConfigs.First(config => config.CurrencyType == currencyType).Value;
    }
}