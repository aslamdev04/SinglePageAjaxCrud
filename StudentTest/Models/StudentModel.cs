using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentTest.Models
{
    public class StudentModel
    {
        public int st_id {  get; set; }
        public string name {  get; set; }
        public string college {  get; set; }
        public string course { get; set; }    
        public int s_id { get; set; }
        public string state {  get; set; }

        public int c_id {  get; set; }
        public string city {  get; set; }
        public string gender {  get; set; }
    }
}