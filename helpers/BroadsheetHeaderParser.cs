using System.Collections.Generic;

namespace E_LEARNP.helpers
{
    public static class BroadsheetHeaderParser
    {
        public static (List<string> ExamIds, List<string> CATypes) ParseHeader(List<string> headerColumns)
        {
            var examIds = new List<string>();
            var caTypes = new List<string>();

            foreach (var col in headerColumns)
            {
                if (col.Contains("-EX")) examIds.Add(col);
                else if (col != "Student Name") caTypes.Add(col);
            }

            return (examIds, caTypes);
        }
    }

}
