using System;
using Gameplay.Features.AI.Enemy;
using Gameplay.Features.DefenceBuilding;
using Persistance.Features.EntityCore;

namespace Gameplay.Features.Stages
{
    public class StagesFactory : IStagesFactory
    {
        private readonly IEnemyFactory _enemyFactory;
        private readonly IDefenseTargetService _defenseTargetService;
        public StagesFactory(IEnemyFactory enemyFactory, IDefenseTargetService defenseTargetService)
        {
            _enemyFactory = enemyFactory;
            _defenseTargetService = defenseTargetService;
        }

        public IStage Create(StageConfig stageConfig)
        {
            switch (stageConfig)
            {
                case WaveStageConfig waveStageConfig:
                    return new WaveStage(waveStageConfig, _enemyFactory, _defenseTargetService);
                
                default:
                    throw new ArgumentException($"Unknown stage config: {stageConfig}");
            }
        }
    }
}