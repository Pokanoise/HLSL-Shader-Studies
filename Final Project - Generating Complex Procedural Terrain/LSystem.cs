using System;
using System.Collections.Generic;
using System.Text;

namespace Cellular_Shading_for_Organic_Topology
{
    public class LSystem
    {
        public string Axiom { get; private set; }
        public Dictionary<char, string> Rules { get; private set; }
        public string Current { get; private set; }
        public LSystem(string axiom)
        {
            Axiom = axiom;
            Current = axiom;
            Rules = new Dictionary<char, string>();
        }

        public void AddRule(char symbol, string replacement)
        {
            Rules[symbol] = replacement;
        }

        public void Generate(int iterations)
        {
            Current = Axiom;
            for (int i = 0; i < iterations; i++)
            {
                StringBuilder next = new StringBuilder();
                foreach (char c in Current)
                {
                    if (Rules.ContainsKey(c))
                        next.Append(Rules[c]);
                    else
                        next.Append(c); // Keep unchanged
                }
                Current = next.ToString();
            }
        }

        public string GetResult()
        {
            return Current;
        }

    }
}
