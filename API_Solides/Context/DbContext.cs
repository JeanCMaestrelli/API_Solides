using System.Data;
using System.Data.SqlClient;

namespace API_Solides.Context
{
    public class DbContext
    {
        SqlConnection connSql = new SqlConnection();
        public SqlCommand cmdSql = new SqlCommand();
        public SqlConnection conectarBd()
        {
            desconectarBD();
            connSql.ConnectionString = (System.Environment.GetEnvironmentVariable("DB_CONNECTION") ?? throw new System.InvalidOperationException("Configure DB_CONNECTION."));

            if (connSql.State == ConnectionState.Closed)
            {
                connSql.Open();
            }
            return connSql;
        }
        public void desconectarBD()
        {
            if (connSql.State == ConnectionState.Open)
            {
                connSql.Close();
                connSql.Dispose();
            }
        }    
    }
}
