using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DvldDataAccessLayer
{
    public class clsCountryData
    {
        public static int GetDefaultCountry(string CountryName)
        {
            int NumberOfRecords = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"select CountryID from Countries  where CountryName = @CountryName";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CountryName", CountryName);
            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if (Result != null)
                {
                    NumberOfRecords = Convert.ToInt32(Result);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return NumberOfRecords;
        }
        public static DataTable GetAllCountries()
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT CountryID
                     , CountryName
                FROM Countries;
            ";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if(reader.HasRows)
                        dt.Load(reader);
                    }
                }
            }
            catch (Exception ex)
            {

            }

            return dt;

        }
       
      
          public static string GetCountryNameById(int CountryId)
          {
            string CountryName=" ";
            string query = @"
                SELECT CountryName
                FROM Countries
                WHERE CountryID = @CountryID;
            ";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@CountryID", CountryId);
                    connection.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            CountryName = (string)reader["CountryName"];
                        }
                    }
                }
            }
            catch (Exception ex)
            {
               
            }

            return CountryName;
        }
    }
        
    
}

