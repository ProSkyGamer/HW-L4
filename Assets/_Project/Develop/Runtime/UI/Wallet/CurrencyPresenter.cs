#region

using System;
using Runtime.Configs.Meta;
using Runtime.Meta.Features.Wallet;
using Runtime.UI.CommonView;
using Runtime.UI.Core;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.UI.Wallet
{
    public class CurrencyPresenter : IPresenter
    {
        private readonly IReadonlyVariable<int> _currency;
        private readonly CurrencyTypes _currencyType;
        private readonly CurrencyIconConfig _currencyIconConfig;

        private IDisposable _subscription;

        public IconTextView View { get; }

        public CurrencyPresenter(IReadonlyVariable<int> currency, CurrencyTypes currencyType, CurrencyIconConfig currencyIconConfig,
            IconTextView view)
        {
            _currency = currency;
            _currencyType = currencyType;
            _currencyIconConfig = currencyIconConfig;
            View = view;
        }

        private void OnCurrencyChanged(int prevValue, int newValue)
        {
            UpdateValue(newValue);
        }

        private void UpdateValue(int value)
        {
            View.SetText(value.ToString());
        }

        public void Initialize()
        {
            View.SetIcon(_currencyIconConfig.GetSpriteFor(_currencyType));
            UpdateValue(_currency.Value);
            _subscription = _currency.Subscribe(OnCurrencyChanged);
        }

        public void Dispose()
        {
            _subscription?.Dispose();
        }
    }
}