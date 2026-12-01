namespace Day10
{
    internal class ButtonSet(int[] voltages, int numberOfPress)
    {
        public int[] Voltages { get; set; } = voltages;
        public int ButtonPress { get; set; } = numberOfPress;
    }
}
