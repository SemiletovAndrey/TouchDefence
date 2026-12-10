using System;
using System.Collections.Generic;
using System.Linq;
using Contexts.Scripts.Utilities.Reactive;
using Cysharp.Threading.Tasks;
using Gameplay.Features.AI.Enemy;
using Gameplay.Features.DefenceBuilding;
using Gameplay.Features.LifeCycle;
using Gameplay.Features.Sensers;
using Gameplay.Features.SpawnPoint;
using Persistance.Features.EntityCore;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Gameplay.Features.Stages
{
    public class WaveStage : IStage
    {
        private readonly WaveStageConfig _config;
        private readonly IEnemyFactory _enemyFactory;
        private readonly IDefenseTargetService _defenseTargetService;

        private readonly ReactiveEvent _completed = new ReactiveEvent();

        private readonly List<EnemyItemConfig> _pending = new List<EnemyItemConfig>();

        private readonly Dictionary<Entity, IDisposable> _alive = new Dictionary<Entity, IDisposable>();

        private Vector3 _spawnCenter;
        private float _spawnTimer;
        private bool _inProcess;

        public WaveStage(WaveStageConfig config, IEnemyFactory enemyFactory, IDefenseTargetService defenseTargetService)
        {
            _config = config;
            _enemyFactory = enemyFactory;
            _defenseTargetService = defenseTargetService;
        }

        public IReadOnlyEvent CompletedEvent => _completed;

        public void Start()
        {
            if (_inProcess)
                throw new InvalidOperationException("Already started");

            Entity building = _defenseTargetService.Building;
            if (building == null)
                throw new InvalidOperationException("Wave started before the defence building was created");

            _spawnCenter = building.Get<BodyTransform>().Transform.position;

            _pending.Clear();
            _pending.AddRange(_config.EnemyItemConfigs);

            _spawnTimer = 0f;
            _inProcess = true;
        }

        public void Update(float deltaTime)
        {
            if (!_inProcess)
                return;

            TickSpawn(deltaTime);
            
            if (_pending.Count == 0 && _alive.Count == 0)
                ProcessEnd();
        }

        public void Cleanup()
        {
            foreach (IDisposable subscription in _alive.Values)
                subscription.Dispose();

            List<Entity> alive = new List<Entity>(_alive.Keys);

            _alive.Clear();
            _pending.Clear();
            _inProcess = false;

            foreach (Entity enemy in alive)
                enemy.Release();
        }

        public void Dispose()
        {
            foreach (IDisposable subscription in _alive.Values)
                subscription.Dispose();

            _alive.Clear();
            _pending.Clear();
            _inProcess = false;
        }

        private void TickSpawn(float deltaTime)
        {
            if (_pending.Count == 0)
                return;

            _spawnTimer -= deltaTime;

            if (_spawnTimer > 0f)
                return;

            SpawnRandomPending();
            _spawnTimer = GetRandomInterval();
        }

        private void SpawnRandomPending()
        {
            int index = Random.Range(0, _pending.Count);
            EnemyItemConfig enemyConfig = _pending[index];
            _pending.RemoveAt(index);

            Vector3 position = SpawnPointProvider.GetPointOnRing(_config.Radius, _spawnCenter);
            Entity enemy = _enemyFactory.Create(enemyConfig.EntityType, position);

            IDisposable subscription = enemy.Get<IsDead>().Subscribe((wasDead, isDead) =>
            {
                if (isDead)
                    OnEnemyDied(enemy);
            });

            _alive.Add(enemy, subscription);
        }

        private void OnEnemyDied(Entity enemy)
        {
            if (!_alive.TryGetValue(enemy, out IDisposable subscription))
                return;

            subscription.Dispose();
            _alive.Remove(enemy);
        }

        private float GetRandomInterval()
        {
            return Random.Range(_config.MinIntervalSpawn, _config.MaxIntervalSpawn);
        }

        private void ProcessEnd()
        {
            Debug.Log("ProcessEnd");
            _inProcess = false;
            _completed.Invoke();
        }
    }
}