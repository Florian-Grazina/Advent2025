namespace Day11
{
    internal class Path
    {
        public string ActualGate { get; set; }

        public Path(string startingGate)
        {
            ActualGate = startingGate;
        }

        public Path(Path path)
        {
            ActualGate = path.ActualGate;
        }

        public override string ToString()
        {
            return ActualGate;
        }
    }
}
