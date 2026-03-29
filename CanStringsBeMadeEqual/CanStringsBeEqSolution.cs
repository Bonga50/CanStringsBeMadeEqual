using System;
using System.Collections.Generic;
using System.Text;

namespace CanStringsBeMadeEqual
{
    internal class CanStringsBeEqSolution
    {
        public bool CanBeEqual(string s1, string s2)
        {
            for (int i = 0; i < s1.Length - 2; i++)
            {
                char[] w1 = (s1[i].ToString() + s1[i + 2].ToString()).ToCharArray();
                char[] w2 = (s2[i].ToString() + s2[i + 2].ToString()).ToCharArray();

                Array.Sort(w1);
                Array.Sort(w2);

                if (new string(w1) != new string(w2))
                {
                    return false;
                }


            }
            return true;
        }
    }
}
