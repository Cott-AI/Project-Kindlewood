using AI;
using UnityEngine;
using Buildings.RepairSystem.States;

namespace Buildings.RepairSystem
{
    public class BuildingPart : MonoBehaviour
    {
        [Header("Building Part")]
        [SerializeField] private string partName;

        [SerializeField]
        private BuildingPartCondition initialCondition =
            BuildingPartCondition.Broken;

        [Header("Visuals")]
        [SerializeField] private GameObject brokenVisual;
        [SerializeField] private GameObject repairedVisual;

        private StateMachine _stateMachine;

        public string PartName => partName;

        public bool IsRepaired =>
            _stateMachine != null &&
            _stateMachine.IsInState<RepairedState>();

        private void Awake()
        {
            _stateMachine = new StateMachine();

            _stateMachine.RegisterState(new BrokenState(this));
            _stateMachine.RegisterState(new MissingState(this));
            _stateMachine.RegisterState(new RepairedState(this));

            switch (initialCondition)
            {
                case BuildingPartCondition.Broken:
                    _stateMachine.ChangeState<BrokenState>();
                    break;

                case BuildingPartCondition.Missing:
                    _stateMachine.ChangeState<MissingState>();
                    break;

                case BuildingPartCondition.Repaired:
                    _stateMachine.ChangeState<RepairedState>();
                    break;
            }
        }

        public void Repair()
        {
            if (IsRepaired)
                return;

            _stateMachine.ChangeState<RepairedState>();
        }

        public void UpdateVisuals(BuildingPartCondition condition)
        {
            if (brokenVisual != null)
                brokenVisual.SetActive(
                    condition == BuildingPartCondition.Broken);

            if (repairedVisual != null)
                repairedVisual.SetActive(
                    condition == BuildingPartCondition.Repaired);
        }
    }
}