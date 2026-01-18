using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SchoolManagement.Models
{
    public class School
    {
        public int SchoolId { get; set; }
        public string SchoolCode { get; set; }
        public string SchoolName { get; set; }
        public bool IsOpen { get; set; }
        public bool IsDate {  get; set; }
        public string SchoolImageUrl { get; set; }

        public virtual ICollection<TeacherDetails> TeacherDetails { get; set; }

    }
}