using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolReport.Model
{
    public class Classroom
    {
        public string DisplayName { get; set; }
        public Classroom() { }
        public Classroom(string displayName)
        {
            DisplayName = displayName;
        }
    }
}
