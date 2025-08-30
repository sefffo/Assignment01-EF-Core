using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assignment01_EF_Core.Classes;

namespace Assignment01_EF_Core.Classes
{
    public class Course_Inst
    {
        [Key]
        public int InstructorId { get; set; }

        public int CourseId { get; set; }
        public string evaluate { get; set; }
    }
}
