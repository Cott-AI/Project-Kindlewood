using AI;

namespace Buildings.RepairSystem.States
{
    public class RepairedState : IState
    {
        private readonly BuildingPart _part;

        public RepairedState(BuildingPart part)
        {
            _part = part;
        }

        public void OnEnter()
        {
            _part.UpdateVisuals(BuildingPartCondition.Repaired);
        }

        public void Tick() { }

        public void OnExit() { }
    }
}