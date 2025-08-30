using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assignment01_EF_Core.Classes;

namespace Assignment01_EF_Core.Classes
{
    public class Stud_Course
    {

        [Key]
        public int Stud_ID { get; set; }

        public int Course_ID { get; set; }
        public string evaluate { get; set; }


    }
}
