using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppControleVendas.Conexao
{
    public class ConnectionFactory
    {
        public SqlConnection GetConnection()
        {
            string connection = ConfigurationManager.ConnectionStrings["connSqlSeverControleVendas"].ConnectionString;

            return new SqlConnection(connection);
        }
    }
}
