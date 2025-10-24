using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;


namespace adelppb
{
    internal class Login1
    {
        private const string ConnectionString = "Data Source=MYPCPRO\\SQLEXPRESS;;Initial Catalog=loremipsum; Integrated Security=True; TrustServerCertificate=True";
        public static SqlConnection GetConnection()
        {
            SqlConnection conection = new SqlConnection(ConnectionString);
            return conection;
        }
    }
}
    
