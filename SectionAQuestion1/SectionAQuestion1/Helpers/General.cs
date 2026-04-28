using System;
using System.Collections.Generic;
using System.Text;

namespace SectionAQuestion1.Helpers
{
    internal class General
    {
        public int TotalMarks(int mark1, int mark2, int mark3)
        {
            return mark1 + mark2 + mark3;
        }

        public double AverageMarks(int totalMarks)
        {
            return totalMarks / 3.0;
        }

        public string PassOrFail(double averageMarks)
        {
            return averageMarks >= 50 ? "PASS" : "FAIL";
        }
    }
}
