using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace snh.Homework.AdoDotNet
{
    public class Adodotnetservice
    {
        SqlConnectionStringBuilder sql = new SqlConnectionStringBuilder()
        {
            DataSource = ".",
            InitialCatalog = "SLHDotNetTrainingInPersonBatch0",
            UserID = "sa",
            Password = "sasa@123",
            TrustServerCertificate = true

        };
        public void ReadTbl()
        {
            SqlConnection conn = new SqlConnection(sql.ConnectionString);
            conn.Open();
            String query = @"
SELECT [StudentId]
      ,[Studentno]
      ,[Studentname]
      ,[Fathername]
      ,[Dateofbirth]
      ,[Gender]
      ,[Address]
      ,[Phno]
      ,[Deleteflag]
  FROM [dbo].[Student.Pj]";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable Dt = new DataTable();
            adapter.Fill(Dt);
            

            foreach (DataRow dr in Dt.Rows) {

                Console.WriteLine($"{dr["Studentname"]} - {dr["Fathername"]} - {dr["Gender"]} - {dr["Dateofbirth"]}");

            
            }

        }
        public void CreateTbl()
        {
            SqlConnection conn = new SqlConnection(sql.ConnectionString);
            conn.Open();
            String queryinsert = @"
INSERT INTO [dbo].[Student.Pj]
           ([Studentno]
           ,[Studentname]
           ,[Fathername]
           ,[Dateofbirth]
           ,[Gender]
           ,[Address]
           ,[Phno]
           ,[Deleteflag])
     VALUES
           (5, 'bo paing gyi', 'bo ye myint', '2000-01-01 10:00:00.000', 'male', 'dagon','09788343435',0)";
            SqlCommand cmd = new SqlCommand(queryinsert, conn);
            cmd.ExecuteNonQuery();

            int results = cmd.ExecuteNonQuery();
            Console.WriteLine(results > 0 ? "Saving successful " : "Saving Failed");
           


        }
        public void update()
        {
            SqlConnection conn = new SqlConnection(sql.ConnectionString);
            conn.Open();
            String queryinsert = @"
                    update [Student.Pj]
                    set Fathername = 'Ba Ba Gyi'
                    where StudentId = 2";
            SqlCommand cmd = new SqlCommand(queryinsert, conn);
            cmd.ExecuteNonQuery();
            int results = cmd.ExecuteNonQuery();
            Console.WriteLine(results > 0 ? "Saving successful " : "Saving Failed");


        }
        public void delete()
        {

            SqlConnection conn = new SqlConnection(sql.ConnectionString);
            conn.Open();
            String queryinsert = @"
                        update [Student.Pj]
                        set Deleteflag = 1
                        where StudentId = 6";
            SqlCommand cmd = new SqlCommand(queryinsert, conn);
            cmd.ExecuteNonQuery();

            int results = cmd.ExecuteNonQuery();
            Console.WriteLine(results > 0 ? "Saving successful " : "Saving Failed");


        }
    }
}

