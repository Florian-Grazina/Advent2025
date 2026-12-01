namespace Day11
{
    internal class Gate
    {
        public string Name { get; set; }
        public string[] Outputs { get; set; } = [];

        public Gate(string line)
        {
            var ok = line.Split(": ");
            Name = ok[0];

            Outputs = ok[1].Split(" ");
        }

        public Gate()
        {
            Name = "out";
        }

        public Path[] TravelThrough(Path path)
        {
            return Outputs.Select(nextGate => {
                Path newPath = new(path)
                {
                    ActualGate = nextGate
                };
                return newPath;
            }).ToArray();
        }
    }
}
