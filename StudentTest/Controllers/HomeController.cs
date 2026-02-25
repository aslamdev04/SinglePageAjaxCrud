using StudentTest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.SqlClient;
using System.Data;
namespace StudentTest.Controllers
{
    public class HomeController : Controller
    {
        DBLAyer db = new DBLAyer();
        public ActionResult Index()
        {
            DataTable state = db.selectstudent("sp_state");
        
            ViewBag.state = state;
            return View();
        }
        [HttpPost]
        public ActionResult Index(StudentModel model)
        {
          int rs=  db.EXECUTEDML("sp_student", new SqlParameter[]
            {
                new SqlParameter("Name",model.name),
                new SqlParameter("college",model.college),
                new SqlParameter("course",model.course),
                new SqlParameter("state",model.state),
                new SqlParameter("city",model.city),
                new SqlParameter("gender",model.gender),
                new SqlParameter("action",1)

            });
        
            
                return Json(rs, JsonRequestBehavior.AllowGet);
            
            
        }
        public JsonResult getcity(int s_id)
        {
            List<StudentModel> city = db.getcity("sp_city", new SqlParameter[]
  {
       new SqlParameter("s_id",s_id)

  });
            return Json(city, JsonRequestBehavior.AllowGet);
        }

        public JsonResult selectdata()
        {
           List<StudentModel> list= db.getstudent("sp_student", new SqlParameter("action", 5));
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        public JsonResult deletestudent( int st_id)
        {
          int rs = db.EXECUTEDML("sp_student", new SqlParameter[]
            {
                new SqlParameter("action",3),
                new SqlParameter("st_id",st_id)
            });
            
            return Json(rs, JsonRequestBehavior.AllowGet);
        }

        public JsonResult getoneuser(int st_id)
        {
           List<StudentModel> list= db.getonestudent("sp_student", new SqlParameter[]
            {
                new SqlParameter("action",4),
                new SqlParameter("st_id",st_id),

            });
            return Json(list[0], JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult editform(StudentModel model, int st_id)
        {
          int rs=  db.EXECUTEDML("sp_student", new SqlParameter[] {
            new SqlParameter("action",2),
            new SqlParameter("st_id",st_id),
            new SqlParameter("name",model.name),
             new SqlParameter("college",model.college),
                new SqlParameter("course",model.course),
                new SqlParameter("state",model.state),
                new SqlParameter("city",model.city),
                new SqlParameter("gender",model.gender),
            
            });
            return Json(rs, JsonRequestBehavior.AllowGet);

        }
    }

}