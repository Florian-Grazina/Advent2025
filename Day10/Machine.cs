using System.Text.RegularExpressions;

namespace Day10
{
    internal class Machine
    {
        public string Lights { get; set; }
        public List<int>[] Buttons { get; set; } = [];

        public readonly Regex REGEX_LIGHT = new(@"\[(.+)\]");
        public readonly Regex REGEX_BUTTON = new(@"\(([\d+,?]+)\)");

        public Machine(string line)
        {
            MatchCollection lightsMatch = REGEX_LIGHT.Matches(line);
            string lights = lightsMatch[0].Groups[1].Value;
            Lights = lights;

            MatchCollection buttonsCollection = REGEX_BUTTON.Matches(line);
            Buttons = new List<int>[buttonsCollection.Count];
            for(int i = 0; i < buttonsCollection.Count; i++)
            {
                List<int> buttons = [];
                foreach (var item in buttonsCollection[i].Groups[1].Value.Split(','))
                    buttons.Add(int.Parse(item));

                Buttons[i] = buttons;
            }
        }
    }
}
