#region

using System;
using Runtime.Infrastructure.DI;

#endregion

namespace Runtime.UI.Core
{
    public interface IPresenter : IInitializable, IDisposable
    {
    }
}