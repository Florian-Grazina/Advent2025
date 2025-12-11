using Common;

namespace Day10
{
    public class Puzzle : DayPuzzle
    {
        public override long SolvePart1()
        {
            List<Machine> machine = [];

            foreach(string line in _input)
                machine.Add(new Machine(line));

            return 0;
        }

        public override long SolvePart2()
        {
            return 0;
        }
    }
}
