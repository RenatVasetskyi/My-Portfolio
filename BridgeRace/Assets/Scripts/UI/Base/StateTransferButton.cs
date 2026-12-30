using Architecture.States;
using Architecture.States.Interfaces;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace UI.Base
{
    public class StateTransferButton : MonoBehaviour
    {
        [SerializeField] private StateType _stateType;

        [SerializeField] protected Button _button;

        private IStateMachine _stateMachine;
        
        [Inject]
        public void Construct(IStateMachine stateMachine)
        {
            _stateMachine = stateMachine;
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(ChangeState);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(ChangeState);
        }

        protected virtual void ChangeState()
        {
            switch (_stateType)
            {
                case StateType.None:
                    Debug.LogError("State not selected on gameObject: " + gameObject.name);
                    break;
                case StateType.LoadMainMenu:
                    _stateMachine.Enter<LoadMainMenuState>();
                    break;
                case StateType.LoadGame:
                    _stateMachine.Enter<LoadGameState>();
                    break;
            }
        }
    }
}