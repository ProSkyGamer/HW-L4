#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Infrastructure.DI;
using UnityEngine;

#endregion

public class TestGameplay : MonoBehaviour
{
    private DIContainer _container;
    private EntitiesFactory _entitiesFactory;

    private bool _isRunning;

    private Entity _entity;

    public void Initialize(DIContainer container)
    {
        _container = container;

        _entitiesFactory = container.Resolve<EntitiesFactory>();
    }

    public void Run()
    {
        _isRunning = true;

        _entity = _entitiesFactory.CreateTestEntity(Vector3.zero);
    }

    public void Update()
    {
        if (_isRunning == false)
            return;

        Vector3 input = new(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
        _entity.MoveDirection.Value = input;
    }
}