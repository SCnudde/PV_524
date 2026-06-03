using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using static System.Console;
using System.Data;

namespace Lesson_storage_procedure
{
    internal class Program
    {
        static void Main(string[] args)
        {                        
           
            string connect = ConfigurationManager.ConnectionStrings["PV_524_CNUDDE"].ConnectionString;
            using (SqlConnection connection = new SqlConnection(connect))
            {
                connection.Open();

                //1 ByID

                //ByID как мы передаём параметры
                string custID = "dbo.stp_CustomerByID";
                SqlCommand cmd = new SqlCommand(custID, connection);
                cmd.CommandType = CommandType.StoredProcedure; //!!!! Таким образом, определяем, что теперь у нас хранимая процедура

                //вызов команды первый вариант ЛУЧШЕ ИСПОЛЬЗОВАТЬ, ТИП ДАННЫХ УКАЗЫВАЕТСЯ ЯВНО

                // 1.1

                //SqlParameter c_id = cmd.Parameters.Add("@customerId",SqlDbType.Int); Вызов команды для передачи параметров!
                //c_id.Value = 2;

                //1.2 вызов команды

                //cmd.Parameters.AddWithValue("@customerId", 2);
                //SqlDataReader dr = cmd.ExecuteReader();

                //while (dr.Read())
                //{
                //    var f0 = dr[0];
                //    var f2 = dr[2];
                //    var f5 = dr[3];
                //    WriteLine($" {f0,5} {f2,15} {f5,10}");
                //}

                //2.ADD

                //2.1.a Insert customer ADD - output

                //string custId = "dbo.stp_CustomerAdd";
                //SqlCommand cmd = new SqlCommand(custId, connection);
                //cmd.CommandType = CommandType.StoredProcedure;
                //cmd.Parameters.AddWithValue("@FirstName", "Sergei");
                //cmd.Parameters.AddWithValue("@LastName", "Cnudde");
                //cmd.Parameters.AddWithValue("@DateOfBirth", DateTime.Now.ToShortDateString());
                //SqlParameter cust_id = cmd.Parameters.Add("@CustomerID", SqlDbType.Int);
                //cust_id.Direction = ParameterDirection.Output;
                //cmd.ExecuteNonQuery();
                //WriteLine((int)cust_id.Value);

                //2.1.b SQLCommandBuilder

                //string custId = "dbo.stp_CustomerAdd";
                //SqlCommand cmd = new SqlCommand(custId, connection);
                //cmd.CommandType = CommandType.StoredProcedure;
                //SqlCommandBuilder.DeriveParameters(cmd);

                //cmd.Parameters[1].Value = "NewFN";
                //cmd.Parameters[2].Value = "NewLN";
                //cmd.Parameters[3].Value = DateTime.Now.AddYears(-20).ToShortDateString();
                //cmd.Parameters[4].Value = DBNull.Value;
                //cmd.ExecuteNonQuery();
                //int new_id = (int)cmd.Parameters[4].Value;
                //WriteLine(new_id);


                //2.2 Insert customer ADD - return

                //string custId = "dbo.stp_CustomerAdd_2";
                //SqlCommand cmd = new SqlCommand(custId, connection);
                //cmd.CommandType = CommandType.StoredProcedure;
                //cmd.Parameters.AddWithValue("@FirstName", "Ivan");
                //cmd.Parameters.AddWithValue("@LastName", "Ivanov");
                //cmd.Parameters.AddWithValue("@DateOfBirth", "2000-05-10");
                //SqlParameter cust_id = cmd.Parameters.Add("@CustomerID", SqlDbType.Int);
                //cust_id.Direction = ParameterDirection.ReturnValue;
                //cmd.ExecuteNonQuery();
                //int new_id = (int)cmd.Parameters["@CustomerID"].Value; //Parameters[0].Value
                //WriteLine(new_id);

                //3 delete

                //string custId = "dbo.stp_CustomerDelete";
                //SqlCommand cmd = new SqlCommand(custId, connection);
                //cmd.CommandType = CommandType.StoredProcedure;
                //cmd.Parameters.AddWithValue("@customerID", 5);
                //cmd.Parameters.AddWithValue("@Result", 0);
                //int res = cmd.ExecuteNonQuery();
                //WriteLine(res);

                //Get_all_customers

                string custALL = "dbo.stp_CustomerALL";
                SqlCommand command = new SqlCommand(custALL, connection);
                command.CommandType = CommandType.StoredProcedure;

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    var id = reader[0];
                    var First_Name = reader[1];
                    var Last_Name = reader[2];
                    var Date_of_birth = reader[3];
                    var Picture = reader[4];
                    WriteLine($" {id,5} {First_Name,15} {Last_Name,15} {Date_of_birth,25} {Picture,10}");
                }

            
            
            }
        }
    }
}
