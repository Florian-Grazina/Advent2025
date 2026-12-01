using Common;
using System.Text.RegularExpressions;

namespace Day10
{
    internal class Machine
    {
        public bool[] LightsToMatch { get; set; }

        public Button[] Buttons { get; set; } = [];

        public int[] VoltageToMatch { get; set; }

        public readonly Regex REGEX_LIGHT = new(@"\[(.+)\]");
        public readonly Regex REGEX_BUTTON = new(@"\(([\d+,?]+)\)");
        public readonly Regex REGEX_VOLTAGE = new(@"\{([\d+,?]+)\}");

        public Machine(string line)
        {
            MatchCollection lightsMatch = REGEX_LIGHT.Matches(line);
            string lights = lightsMatch[0].Groups[1].Value;

            LightsToMatch = new bool[lights.Length];

            for (int i = 0; i < lights.Length; i++)
                LightsToMatch[i] = lights[i] == '#';

            MatchCollection buttonsCollection = REGEX_BUTTON.Matches(line);
            Buttons = new Button[buttonsCollection.Count];
            for (int i = 0; i < buttonsCollection.Count; i++)
            {
                List<int> buttons = [];
                foreach (var item in buttonsCollection[i].Groups[1].Value.Split(','))
                    buttons.Add(int.Parse(item));

                Buttons[i] = new(buttons);
            }

            MatchCollection voltageCollection = REGEX_VOLTAGE.Matches(line);
            int[] voltage = voltageCollection[0].Groups[1].Value.Split(',').Select(g => int.Parse(g.ToString())).ToArray();
            VoltageToMatch = voltage;
        }

        public int GetNumberOfPress()
        {
            IEnumerable<IEnumerable<Button>> allButtonsPosibility = Helper.Subsets(Buttons).OrderBy(sub => sub.Count());

            foreach (IEnumerable<Button> buttonSubset in allButtonsPosibility)
            {
                var lightsBlank = new bool[LightsToMatch.Length];
                Press(buttonSubset, lightsBlank);
                if (lightsBlank.SequenceEqual(LightsToMatch))
                    return buttonSubset.Count();
            }
            return 0;
        }

        public int GetNumerOfPressVoltage()
        {
            IEnumerable<ButtonSet> buttonSets = GetButtonSetCollection();

            Dictionary<string, VoltageResult> results = [];

            foreach (ButtonSet button in buttonSets)
            {
                VoltageResult result = new(button);
                results.Add(result.GetId(), result);
            }

            int lowestPress = int.MaxValue;

            while (results.Count > 0)
            {
                Dictionary<string, VoltageResult> subResult = [];

                foreach (var result in results)
                {
                    foreach (ButtonSet buttonSet in buttonSets)
                    {
                        VoltageResult newResult = MergeResult(result.Value, buttonSet);

                        if(subResult.TryGetValue(newResult.GetId(), out VoltageResult oldResult))
                        {
                            if(oldResult.NumberOfPress > newResult.NumberOfPress)
                                subResult[newResult.GetId()] = newResult;
                            continue;
                        }

                        if (newResult.CurrentVoltageIsHigher(VoltageToMatch))
                            continue;

                        if (newResult.NumberOfPress > lowestPress)
                            continue;

                        if (newResult.CurrentVoltage.SequenceEqual(VoltageToMatch))
                        {
                            lowestPress = newResult.NumberOfPress;
                            continue;
                        }

                        subResult.Add(newResult.GetId(), newResult);
                    }
                }

                results = subResult;
            }

            return lowestPress;
        }



        private void Press(IEnumerable<Button> buttonToPress, bool[] lights)
        {
            foreach (var button in buttonToPress)
                foreach (int s in button.Switchs)
                    lights[s] = !lights[s];
        }

        private IEnumerable<ButtonSet> GetButtonSetCollection()
        {
            IEnumerable<IEnumerable<Button>> allButtonsPosibility = Helper.Subsets(Buttons).OrderByDescending(sub => sub.Count());
            List<ButtonSet> buttonSetCollection = [];

            foreach (ButtonSet result in allButtonsPosibility.Select(PressVoltage))
            {
                ButtonSet? existingSet = buttonSetCollection.FirstOrDefault(bs => bs.Voltages.SequenceEqual(result.Voltages));
                if (existingSet != null)
                {
                    if (result.ButtonPress < existingSet.ButtonPress)
                        existingSet.ButtonPress = result.ButtonPress;
                }

                else
                    buttonSetCollection.Add(result);
            }

            return buttonSetCollection;
        }

        private ButtonSet PressVoltage(IEnumerable<Button> buttonSubset)
        {
            int[] toAdd = new int[VoltageToMatch.Length];

            foreach (var button in buttonSubset)
                foreach (int s in button.Switchs)
                    toAdd[s]++;


            int numberOfPress = buttonSubset.Count();
            int[] voltage = toAdd;
            return new(voltage, numberOfPress);
        }

        private VoltageResult MergeResult(VoltageResult result, ButtonSet buttonSet)
        {
            int[] toAdd = (int[])result.CurrentVoltage.Clone();

            for (int i = 0; i < toAdd.Length; i++)
                toAdd[i] += buttonSet.Voltages[i];

            return new VoltageResult(toAdd, result.NumberOfPress + buttonSet.ButtonPress);
        }
    }
}
