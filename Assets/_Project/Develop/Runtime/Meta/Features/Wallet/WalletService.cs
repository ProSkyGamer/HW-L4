#region

using System;
using System.Collections.Generic;
using System.Linq;
using Runtime.Utilities.DataManager;
using Runtime.Utilities.DataManager.DataProviders;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Meta.Features.Wallet
{
    public class WalletService : IDataReader<PlayerData>, IDataWriter<PlayerData>
    {
        private readonly Dictionary<CurrencyTypes, ReactiveVariable<int>> _currencies;

        public WalletService(Dictionary<CurrencyTypes, ReactiveVariable<int>> currencies, PlayerDataProvider playerDataProvider)
        {
            _currencies = new Dictionary<CurrencyTypes, ReactiveVariable<int>>(currencies);

            playerDataProvider.RegisterReader(this);
            playerDataProvider.RegisterWriter(this);
        }

        public List<CurrencyTypes> AvailableCurrencies => _currencies.Keys.ToList();

        public IReadonlyVariable<int> GetCurrency(CurrencyTypes type)
        {
            return _currencies[type];
        }

        public bool Enough(CurrencyTypes currencyTypes, int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException($"{nameof(amount)} cannot be negative)");

            return _currencies[currencyTypes].Value >= amount;
        }

        public void AddCurrency(CurrencyTypes currencyTypes, int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException($"{nameof(amount)} cannot be negative)");

            _currencies[currencyTypes].Value += amount;
        }

        public void RemoveCurrency(CurrencyTypes currencyTypes, int amount)
        {
            if (Enough(currencyTypes, amount) == false)
                throw new InvalidOperationException(
                    $"Not enough currency: {currencyTypes} requested {amount}, while having {_currencies[currencyTypes].Value}");

            if (amount < 0)
                throw new ArgumentOutOfRangeException($"{nameof(amount)} cannot be negative)");

            _currencies[currencyTypes].Value -= amount;
        }

        public void ReadFrom(PlayerData data)
        {
            foreach (KeyValuePair<CurrencyTypes, int> currency in data.WalletData)
            {
                if (_currencies.TryGetValue(currency.Key, out ReactiveVariable<int> currencyVariable) == false)
                    _currencies.Add(currency.Key, new ReactiveVariable<int>(currency.Value));
                else
                    currencyVariable.Value = currency.Value;
            }
        }

        public void WriteTo(PlayerData data)
        {
            foreach (KeyValuePair<CurrencyTypes, ReactiveVariable<int>> currency in _currencies)
            {
                data.WalletData[currency.Key] = currency.Value.Value;
            }
        }
    }
}