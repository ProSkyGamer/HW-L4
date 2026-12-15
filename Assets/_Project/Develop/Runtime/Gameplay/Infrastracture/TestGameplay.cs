#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Features.AI;
using Runtime.Gameplay.Features.Team;
using Runtime.Infrastructure.DI;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

public class TestGameplay : MonoBehaviour
{
    private DIContainer _container;
    private EntitiesFactory _entitiesFactory;

    private bool _isRunning;

    private Entity _mainHeroEntity;
    private Entity _enemyEntity;
    private BrainsFactory _brainsFactory;

    public void Initialize(DIContainer container)
    {
        _container = container;

        _entitiesFactory = container.Resolve<EntitiesFactory>();
        _brainsFactory = container.Resolve<BrainsFactory>();
    }

    public void Run()
    {
        _mainHeroEntity = _entitiesFactory.CreateRigidbodyEntity(new Vector3(3f, 0f, 3f));
        _brainsFactory.CreateHeroBrainFor(_mainHeroEntity);
        _mainHeroEntity.AddEntityTeam(new ReactiveVariable<Teams>(Teams.MainCharacter));

        _enemyEntity = _entitiesFactory.CreateGhostEntity(new Vector3(0f, 0f, 0f));
        _brainsFactory.CreateGhostRandomTeleportBrainFor(_enemyEntity);
        _enemyEntity.AddEntityTeam(new ReactiveVariable<Teams>(Teams.Enemies));

        _isRunning = true;
    }

    public void Update()
    {
        if (_isRunning == false)
            return;

        /*Vector3 input = new(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));

        _mainHeroEntity.MoveDirection.Value = input;
        _mainHeroEntity.RotationDirection.Value = input;*/

        if (Input.GetKeyDown(KeyCode.E))
            _mainHeroEntity.DealAoEDamageRequest?.Invoke(25f);
    }
}