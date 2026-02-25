using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data;

namespace StudentTest.Models
{
    public class DBLAyer
    {
        SqlConnection connection;
        SqlCommand command;
        public DBLAyer()
        {
            connection = new SqlConnection(ConfigurationManager.ConnectionStrings["constr"].ConnectionString);
        }
        private void InitializeCommand(string proc_name, params SqlParameter[] parameters)
        {
            command = new SqlCommand(proc_name, connection);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.Parameters.AddRange(parameters);
        }
        public int EXECUTEDML(string proc_naem,params SqlParameter[] parameters)
        {
            InitializeCommand(proc_naem, parameters);
            connection.Open();
            int rs=command.ExecuteNonQuery();
            connection.Close();
            return rs;
        }
        public DataTable selectstudent(string proc_name,params SqlParameter[] parameters)
        {
            InitializeCommand(proc_name, parameters)  ;
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dt=new DataTable();
           adapter.Fill(dt);
            return dt;
        }
        public DataTable selectstudent(string proc_name)
        {
          command=new SqlCommand(proc_name, connection);
            command.CommandType = CommandType.StoredProcedure;
            
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }
        public List<StudentModel> getcity(string proc_name, params SqlParameter[] parameters)
        {
            InitializeCommand(proc_name, parameters);
            List<StudentModel> list = new List<StudentModel>();
            connection.Open();
            SqlDataReader dr = command.ExecuteReader();
         
            while (dr.Read())
            {
                StudentModel student = new StudentModel();
                student.c_id = dr["c_id"] == DBNull.Value ? 0 : Convert.ToInt32(dr["c_id"]);
                student.city = dr["c_name"] == DBNull.Value ? null : dr["c_name"].ToString();
                list.Add(student);
            }
            connection.Close();
            return list;
        }

        public List<StudentModel> getstudent(string proc_name, params SqlParameter[] parameters)
        {
            InitializeCommand(proc_name, parameters);
            List<StudentModel> list = new List<StudentModel>();
            connection.Open();
            SqlDataReader dr = command.ExecuteReader();

            while (dr.Read())
            {
                StudentModel student = new StudentModel();
              
                student.name = dr["name"] == DBNull.Value ? null : dr["name"].ToString();
                student.st_id = dr["st_id"] == DBNull.Value ? 0 : Convert.ToInt32(dr["st_id"]);
                student.city = dr["c_name"] == DBNull.Value ? null : dr["c_name"].ToString(); 
                student.state = dr["state_name"] == DBNull.Value ? null : dr["state_name"].ToString();

                student.course = dr["course"] == DBNull.Value ? null : dr["course"].ToString();
                student.college = dr["college"] == DBNull.Value ? null : dr["college"].ToString();
                student.gender = dr["gender"] == DBNull.Value ? null : dr["gender"].ToString();
                list.Add(student);
            }
            connection.Close();
            return list;
        }

        public List<StudentModel> getonestudent(string proc_name, params SqlParameter[] parameters)
        {
            InitializeCommand(proc_name, parameters);
            List<StudentModel> list = new List<StudentModel>();
            connection.Open();
            SqlDataReader dr = command.ExecuteReader();

            while (dr.Read())
            {
                StudentModel student = new StudentModel();

                student.name = dr["name"] == DBNull.Value ? null : dr["name"].ToString();
                student.st_id = dr["st_id"] == DBNull.Value ? 0 : Convert.ToInt32(dr["st_id"]);
               
                student.state = dr["state"] == DBNull.Value ? null : dr["state"].ToString();
                student.city = dr["city"] == DBNull.Value ? null : dr["city"].ToString();

                student.course = dr["course"] == DBNull.Value ? null : dr["course"].ToString();
                student.college = dr["college"] == DBNull.Value ? null : dr["college"].ToString();
                student.gender = dr["gender"] == DBNull.Value ? null : dr["gender"].ToString();
                list.Add(student);
            }
            connection.Close();
            return list;
        }

    }
}