using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace SchoolManagement.Models
{
    public class SchoolDataContext : DbContext
    {
        public SchoolDataContext() : base("SchoolDbContext") 
        {
        }
        public DbSet<School> schools { get; set; }
        public DbSet<Teacher> teachers { get; set; }
        public DbSet<TeacherDetails> teacherDetails { get; set; }
    }
}