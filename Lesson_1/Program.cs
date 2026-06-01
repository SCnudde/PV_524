using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using static System.Console;

// Server = myServerAddress; Database = myDataBase; Trusted_Connection = True;

/*string connectionstring = "Data Source=127.0.0.1; Database=Academy; Trusted_Connection=True";
// 1 вариант 
SqlConnection conn = new SqlConnection();
conn.ConnectionString = connectionstring;
// 2 вариант
SqlConnection conn = new SqlConnection(connectionstring);
// 3 вариант создавая анонимную строку 
SqlConnection conn = new SqlConnection("Data Source=127.0.0.1; Database=Academy; Trusted_Connection=True");


2- запросы
SqlCommand  -  ExecuReader() - table 
               ExecuteScalar() - функции агрегирования (count, summ, avg, min/max )
               ExecuteNonQuery() - int, ( insert, update, delete)
*/

namespace Lesson_1
{
    internal class Program
    {
        static void Main(string[] args)
        {         
                      
            
            string connect = ConfigurationManager.ConnectionStrings["PV_524_CNUDDE"].ConnectionString;
            using (SqlConnection connection = new SqlConnection(connect))
            {
                connection.Open ();
                //Console.WriteLine("OK");

                //string sqlcommand = "select * from dbo.Employee";
                //SqlCommand cmd = new SqlCommand(sqlcommand, connection);
                //SqlDataReader dr = cmd.ExecuteReader();

                //while (dr.Read())
                //{
                //    var f0 = dr["EmployeeID"];
                //    var f2 = dr["LastName"];
                //    var f5 = dr["Salary"];
                //    WriteLine($" {f0,5} {f2,15} {f5,10}");
                //}

                //2) ExecuteScalar()
                //string sqlcommand = "select sum(Salary) from Employee";
                //SqlCommand cmd = new SqlCommand(sqlcommand, connection);
                //object res = cmd.ExecuteScalar();
                //WriteLine($" Salary total = {res}");

                //INsert
                //string sqlcommand = "insert into Position(PositionName) values('Boss')";
                //SqlCommand cmd = new SqlCommand(sqlcommand, connection);
                //object res = cmd.ExecuteNonQuery();
                //WriteLine(res);

                //Update
                string sqlcommand = "update Position Set PositionName = 'Big Boss' WHERE PositionName = 'Boss' ";
                SqlCommand cmd = new SqlCommand(sqlcommand, connection);
                object res = cmd.ExecuteNonQuery();
                WriteLine(res);


                //DELETE
                //string sqlcommand = "delete Employee where Salary>=1800";
                //SqlCommand cmd = new SqlCommand(sqlcommand, connection);
                //object res = cmd.ExecuteNonQuery();
                //WriteLine(res);

            }





        }
    }
}
