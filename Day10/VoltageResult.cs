
namespace Day10
{
    internal struct VoltageResult
    {
        public string Id => GetId();
        public int NumberOfPress { get; set; }
        public int[] CurrentVoltage { get; init; }

        public VoltageResult(int[] currentVoltage, int numberOfPress)
        {
            NumberOfPress = numberOfPress;
            CurrentVoltage = currentVoltage;
        }

        public VoltageResult(ButtonSet buttonSet) : this(buttonSet.Voltages, buttonSet.ButtonPress)
        {
        }

        public bool CurrentVoltageIsHigher(int[] targetVoltage)
        {
            for(int i = 0; i < CurrentVoltage.Length; i++)
            {
                if (CurrentVoltage[i] > targetVoltage[i])
                {
                    return true;
                }
            }
            return false;
        }

        internal string GetId()
        {
            return string.Join(',', CurrentVoltage);
        }
    }
}
