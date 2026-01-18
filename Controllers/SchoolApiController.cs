using SchoolManagement.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;

namespace SchoolManagement.Controllers
{
    public class SchoolApiController : ApiController
    {
        SchoolDataContext db = new SchoolDataContext();
        //Get
        public IHttpActionResult GetSchool()
        {
            var patients = (from p in db.schools select p).ToList();
            return Json(patients);
        }
        //Post
        public IHttpActionResult PostSchool(SchoolRequest request)
        {
            if (request.School == null)
            {
                return BadRequest("School data is null.");
            }
            School oschool = request.School;
            byte[] imageFile = request.ImageFile;
            if (imageFile != null && imageFile.Length > 0)
            {
                string fileName = Guid.NewGuid().ToString() + ".jpg";
                string filePath = Path.Combine("~/Images/", fileName);
                File.WriteAllBytes(HttpContext.Current.Server.MapPath(filePath), imageFile);
                oschool.SchoolImageUrl = filePath;
            }
            School school = new School
            {
                SchoolCode = oschool.SchoolCode,
                SchoolName = oschool.SchoolName,
                IsDate = oschool.IsDate,
                IsOpen = oschool.IsOpen,
                SchoolImageUrl = oschool.SchoolImageUrl
            };
            db.schools.Add(school);
            db.SaveChanges();
            var schoolObj = db.schools.FirstOrDefault(p => p.SchoolCode == oschool.SchoolCode);
            if (schoolObj != null && oschool.TeacherDetails != null)
            {
                foreach (var test in oschool.TeacherDetails)
                {
                    TeacherDetails teacherDetail = new TeacherDetails
                    {
                        SchoolId = schoolObj.SchoolId,
                        TeacherId = test.TeacherId
                    };
                    db.teacherDetails.Add(teacherDetail);
                }
                db.SaveChanges();
            }
            return Ok("School added successfully.");
        }
        //Put
        public IHttpActionResult PutPatient(int id, SchoolRequest request)
        {
            School oschool = db.schools.FirstOrDefault(p => p.SchoolId == id);
            if (id != request.School.SchoolId)
            {
                return BadRequest();
            }
            if (oschool == null)
            {
                return NotFound();
            }
            if (request.School == null)
            {
                return BadRequest("School data is missing.");
            }
            School schoolObj = request.School;
            byte[] imageFile = request.ImageFile;
            if (imageFile != null && imageFile.Length > 0)
            {
                string fileName = Guid.NewGuid().ToString() + ".jpg";
                string filePath = Path.Combine("~/Images/", fileName);
                File.WriteAllBytes(HttpContext.Current.Server.MapPath(filePath), imageFile);
                schoolObj.SchoolImageUrl = filePath;
            }
            oschool.SchoolCode = schoolObj.SchoolCode;
            oschool.SchoolName = schoolObj.SchoolName;
            oschool.IsDate = schoolObj.IsDate;
            oschool.IsOpen = schoolObj.IsOpen;
            oschool.SchoolImageUrl = schoolObj.SchoolImageUrl;
            var existingSchoolDetails = db.teacherDetails.Where(t => t.SchoolId == oschool.SchoolId);
            db.teacherDetails.RemoveRange(existingSchoolDetails);
            if (schoolObj.TeacherDetails != null)
            {
                foreach (var s in schoolObj.TeacherDetails)
                {
                    TeacherDetails teacherDetail = new TeacherDetails
                    {
                        SchoolId = oschool.SchoolId,
                        TeacherId = s.TeacherId
                    };
                    db.teacherDetails.Add(teacherDetail);
                }
            }
            db.SaveChanges();
            return Ok("Successfully updated.");
        }
        //Delete
        public IHttpActionResult DeletePatient(int id)
        {
            var oschool = db.schools.Find(id);
            var teacherDetail = db.teacherDetails.Where(item => item.SchoolId == id).ToList();
            foreach (var item in teacherDetail)
            {
                db.teacherDetails.Remove(item);
            }
            db.schools.Remove(oschool);
            db.SaveChanges();
            return Ok("Successfully deleted.");
        }
    }
}
