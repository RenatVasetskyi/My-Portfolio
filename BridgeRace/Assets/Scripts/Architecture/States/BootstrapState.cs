using System.Threading.Tasks;
using Architecture.Services.Interfaces;
using Architecture.States.Interfaces;
using Extensions;
using UnityEngine;

namespace Architecture.States
{
    public class BootstrapState : IState
    {
        private const string BootSceneName = "Boot";
        private const int TargetFrameRate = 120;

        private readonly ILevelProgressService _levelProgressService;
        private readonly ISceneLoader _sceneLoader;
        private readonly IStateMachine _stateMachine;
        private readonly IUserDataStorage _userDataStorage;

        public BootstrapState(IStateMachine stateMachine, ISceneLoader sceneLoader,
            ILevelProgressService levelProgressService, IUserDataStorage userDataStorage)
        {
            _stateMachine = stateMachine;
            _sceneLoader = sceneLoader;
            _levelProgressService = levelProgressService;
            _userDataStorage = userDataStorage;
        }

        public void Enter()
        {
            Boot().Forget();
        }

        public void Exit()
        {
        }

        private async Task Boot()
        {
            await _sceneLoader.Load(BootSceneName, Application.exitCancellationToken);

            Application.targetFrameRate = TargetFrameRate;
            _levelProgressService.Load();
            _userDataStorage.Load();

            _stateMachine.Enter<LoadMainMenuState>();
        }
    }
}
