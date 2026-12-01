using Common;
using System.Collections.Concurrent;

namespace Day11
{
    public class Puzzle : DayPuzzle
    {
        private readonly ConcurrentDictionary<string, Gate> _gates = [];
        private readonly HashSet<string> _successPaths = [];
        private readonly HashSet<string> _errorPaths = [];

        long _result = 0;

        public override long SolvePart1()
        {
            var paths = _input.Select(s => new Gate(s));

            foreach (var item in paths)
                _gates.TryAdd(item.Name, item);

            _successPaths.Add("out");

            //GoThroughPaths(["svr"], "out");

            return _result;
        }

        public override long SolvePart2()
        {
            var paths = _input.Select(s => new Gate(s));

            foreach (var item in paths)
                _gates.TryAdd(item.Name, item);

            Console.WriteLine("calcul 1/3");
            string start = "svr";
            string success = "fft";
            string error = "out";
            _errorPaths.Clear();
            _successPaths.Clear();
            _successPaths.Add(success);
            GoThroughPaths([start], success, error);
            long result1 = _result;
            _result = 0;

            Console.WriteLine("calcul 2/3");
            start = "fft";
            success = "dac";
            error = "out";
            _errorPaths.Clear();
            _successPaths.Clear();
            _successPaths.Add(success);
            GoThroughPaths([start], success, error);
            long result2 = _result;
            _result = 0;

            Console.WriteLine("calcul 3/3");
            start = "dac";
            success = "out";
            error = "";
            _errorPaths.Clear();
            _successPaths.Clear();
            _successPaths.Add(success);
            GoThroughPaths([start], success, error);
            long result3 = _result;

            return result1*result2*result3;
        }

        private void GoThroughPaths(List<string> pathsId, string target, string error)
        {
            foreach (string path in pathsId)
            {
                string[] newPaths = _gates[path].Outputs;

                List<string> newPathsToCheck = [];

                foreach (string newPath in newPaths)
                {
                    if (_successPaths.Contains(newPath))
                    {
                        _result++;
                        if (newPath != "target")
                            _successPaths.Add(path);
                    }
                    else if (newPath == error)
                        _errorPaths.Add(path);
                    else
                        newPathsToCheck.Add(newPath);
                }

                GoThroughPaths(newPathsToCheck, target, error);
            }
        }
    }
}
