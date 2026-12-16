using AI;

namespace Buildings.RepairSystem.States
{
    public class MissingState : IState
    {
        private readonly BuildingPart _part;

        public MissingState(BuildingPart part)
        {
            _part = part;
        }

        public void OnEnter()
        {
            _part.UpdateVisuals(BuildingPartCondition.Missing);
        }

        public void Tick() { }

        public void OnExit() { }
    }
}