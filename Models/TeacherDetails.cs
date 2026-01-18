using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SchoolManagement.Models
{
    public class TeacherDetails
    {
        public int TeacherDetailsId { get; set; }
        public int TeacherId { get; set; }
        public int SchoolId {  get; set; }
    }
}