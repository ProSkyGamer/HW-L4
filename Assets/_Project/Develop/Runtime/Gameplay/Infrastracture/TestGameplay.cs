#region

using System.Collections.Generic;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Infrastructure.DI;
using UnityEngine;

#endregion

public class TestGameplay : MonoBehaviour
{
    private DIContainer _container;
    private EntitiesFactory _entitiesFactory;

    private bool _isRunning;

    private readonly List<Entity> _entities = new();

    public void Initialize(DIContainer container)
    {
        _container = container;

        _entitiesFactory = container.Resolve<EntitiesFactory>();
    }

    public void Run()
    {
        _isRunning = true;

        _entities.Add(_entitiesFactory.CreateCharacterControllerEntity(new Vector3(-3f, 0f, -3f)));
        _entities.Add(_entitiesFactory.CreateRigidbodyEntity(new Vector3(3f, 0f, 3f)));
    }

    public void Update()
    {
        if (_isRunning == false)
            return;

        Vector3 input = new(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));

        foreach (Entity entity in _entities)
        {
            entity.MoveDirection.Value = input;
            entity.RotationDirection.Value = input;
        }
    }
}