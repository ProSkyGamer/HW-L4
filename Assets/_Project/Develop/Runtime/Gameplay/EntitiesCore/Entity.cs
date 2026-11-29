#region

using System;
using System.Collections.Generic;
using Runtime.Gameplay.EntitiesCore.Systems;

#endregion

namespace Runtime.Gameplay.EntitiesCore
{
    public partial class Entity
    {
        private readonly Dictionary<Type, IEntityComponent> _components = new();
        private readonly List<IEntitySystem> _systems = new();

        private readonly List<IInitializableSystem> _initializableSystems = new();
        private readonly List<IUpdatableSystem> _updateableSystems = new();
        private readonly List<IDisposableSystem> _disposableSystems = new();

        public bool IsInit { get; private set; }

        public Entity AddComponent<TComponent>(TComponent component) where TComponent : class, IEntityComponent
        {
            _components.Add(typeof(TComponent), component);

            return this;
        }

        public bool HasComponent<TComponent>() where TComponent : class, IEntityComponent
        {
            return _components.ContainsKey(typeof(TComponent));
        }

        public bool TryGetComponent<TComponent>(out TComponent component) where TComponent : class, IEntityComponent
        {
            if (_components.TryGetValue(typeof(TComponent), out IEntityComponent value))
            {
                component = (TComponent)value;

                return true;
            }

            component = null;

            return false;
        }

        public TComponent GetComponent<TComponent>() where TComponent : class, IEntityComponent
        {
            if (_components.TryGetValue(typeof(TComponent), out IEntityComponent value) == false)
                throw new ArgumentException($"Entity not exists {typeof(TComponent)}");

            return (TComponent)value;
        }

        public Entity AddSystem(IEntitySystem system)
        {
            if (_systems.Contains(system))
                throw new ArgumentException($"Entity system already exists {system.GetType().Name}");

            _systems.Add(system);

            if (system is IInitializableSystem initializableSystem)
            {
                _initializableSystems.Add(initializableSystem);

                if (IsInit)
                    initializableSystem.OnInit(this);
            }

            if (system is IUpdatableSystem updateableSystem)
                _updateableSystems.Add(updateableSystem);

            if (system is IDisposableSystem disposableSystem)
                _disposableSystems.Add(disposableSystem);

            return this;
        }

        public void Initialize()
        {
            foreach (IInitializableSystem initializableSystem in _initializableSystems)
            {
                initializableSystem.OnInit(this);
            }

            IsInit = true;
        }

        public void Update(float deltaTime)
        {
            if (IsInit == false)
                return;

            foreach (IUpdatableSystem updateableSystem in _updateableSystems)
            {
                updateableSystem.OnUpdate(deltaTime);
            }
        }

        public void Dispose()
        {
            foreach (IDisposableSystem disposableSystem in _disposableSystems)
            {
                disposableSystem.OnDispose();
            }

            IsInit = false;
        }
    }
}