using Common;

namespace Day10
{
    public class Puzzle : DayPuzzle
    {
        public override long SolvePart1()
        {
            int result = 0;

            foreach(string line in _input)
                result += new Machine(line).GetNumberOfPress();

            return result;
        }

        public override long SolvePart2()
        {
            int result = 0;
            int index = 1;

            foreach (string line in _input)
            {
                Console.WriteLine($"machine nb {index++} / {_input.Count()}");
                result += new Machine(line).GetNumerOfPressVoltage();
            }

            return result;
        }
    }
}
