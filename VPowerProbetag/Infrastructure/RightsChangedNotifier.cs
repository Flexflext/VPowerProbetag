namespace VPowerProbetag.Infrastructure
{
    public class RightsChangedNotifier
    {
        public event Action? Changed;

        public void Notify()
        {
            Changed?.Invoke();
        }
    }
}
