using AI;

namespace Buildings.RepairSystem.States
{
    public class BrokenState : IState
    {
        private readonly BuildingPart _part;

        public BrokenState(BuildingPart part)
        {
            _part = part;
        }

        public void OnEnter()
        {
            _part.UpdateVisuals(BuildingPartCondition.Broken);
        }

        public void Tick() { }

        public void OnExit() { }
    }
}