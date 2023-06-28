using API_Solides.Context;
using System.Data;
using System.Data.SqlClient;

namespace API_Solides.ApiRM
{
    public class IntegrarRetornoRM
    {
        DbContext conexao = new DbContext();
        string? query;
        string hoje = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day +
                    " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second;
        public void InsertLog(string CODCOLIGADA, string ORIGEM, string JSONENVIO, string JSONRETORNO, string STATUS)
        {
            try
            {
                query = "select Max(id) as id from ZMDPARAMLIDESLOG where CODCOLIGADA = '"+ CODCOLIGADA + "'";
                conexao.cmdSql.Connection = conexao.conectarBd();
                conexao.cmdSql.CommandText = query;
                SqlDataReader readerParametros = conexao.cmdSql.ExecuteReader();

                int ID = 0;
                while (readerParametros.Read())
                {
                    ID = readerParametros["id"] == DBNull.Value ? 0 : Convert.ToInt32(readerParametros["id"]);
                    ID += 1;
                }
                readerParametros.Close();
                string RECCREATEDBY = "INTEGRASOLIDES";
                string RECCREATEDON = hoje;
                string RECMODIFIEDBY = "INTEGRASOLIDES";
                string RECMODIFIEDON = hoje;

                query = "insert into ZMDPARAMLIDESLOG (" +
                    "CODCOLIGADA,ID,ORIGEM,JSONENVIO,JSONRETORNO,STATUS,RECCREATEDBY,RECCREATEDON,RECMODIFIEDBY,RECMODIFIEDON)" +
                    " values ('" + CODCOLIGADA + "','" + ID + "','" + ORIGEM + "','" + JSONENVIO + "','" + JSONRETORNO + "'," +
                    "'" + STATUS + "','" + RECCREATEDBY + "','" + RECCREATEDON + "','" + RECMODIFIEDBY + "','" + RECMODIFIEDON + "')";

                conexao.cmdSql.CommandText = query;
                conexao.cmdSql.ExecuteNonQuery();

                conexao.desconectarBD();

            }
            catch (Exception ex)
            {
                string quebra = "##############################################################";
                string arquivo = Path.GetFullPath("./Logs/") + "InsertLog.txt";
                if (!File.Exists(arquivo))
                    File.Create(arquivo).Dispose();
                File.AppendAllText(@arquivo, quebra+"\n"+query + "\n\n"+ex.Message.ToString()+"\n"+ quebra + "\n") ;
            }
        }

        public void InsertRelacaoID_RM_SOL(string CODCOLIGADA, string ORIGEM, string? IDEXTERNO, string? INDINTERNO)
        {
            try
            {
                string RECCREATEDBY = "INTEGRASOLIDES";
                string RECCREATEDON = hoje;
                string RECMODIFIEDBY = "INTEGRASOLIDES";
                string RECMODIFIEDON = hoje;
                string query = "insert into ZMDPARAMSOLEXTERNALID (" +
                        "CODCOLIGADA,ORIGEM,IDEXTERNO,INDINTERNO,RECCREATEDBY,RECCREATEDON,RECMODIFIEDBY,RECMODIFIEDON)" +
                        " values ('" + CODCOLIGADA + "','" + ORIGEM + "','" + IDEXTERNO + "','" + INDINTERNO + "','"
                        + RECCREATEDBY + "','" + RECCREATEDON + "','" + RECMODIFIEDBY + "','" + RECMODIFIEDON + "')";


                var externoID = ExisteRelacaoID_RM_SOL(CODCOLIGADA, ORIGEM, INDINTERNO);
                if(externoID != IDEXTERNO && externoID != "E")
                {
                    conexao.cmdSql.Connection = conexao.conectarBd();
                    conexao.cmdSql.CommandText = query;
                    conexao.cmdSql.ExecuteNonQuery();
                    conexao.desconectarBD();
                }
                else
                {
                    InsertLog(CODCOLIGADA, ORIGEM, "Erro ao integrar relacao IntegrarRetornoRM -> InsertRelacaoID_RM_SOL \n\n", query, "E");
                }
            }
            catch (Exception ex)
            {
                InsertLog(CODCOLIGADA, ORIGEM, "Erro ao integrar relacao IntegrarRetornoRM -> InsertRelacaoID_RM_SOL \n\n" + query, ex.Message.ToString().Replace("'","").Replace(",",""), "E");
            }
        }

        public void UpdateRelacaoID_RM_SOL(string CODCOLIGADA, string ORIGEM, string? IDEXTERNO, string? INDINTERNO)
        {
            try
            {

                string RECMODIFIEDBY = "INTEGRASOLIDES";
                string RECMODIFIEDON = hoje;

                string query = "update ZMDPARAMSOLEXTERNALID set CODCOLIGADA = '"+ CODCOLIGADA + "',ORIGEM = '"+ ORIGEM + "',IDEXTERNO = '"+ IDEXTERNO + "'," +
                    "INDINTERNO = '"+ INDINTERNO + "',RECMODIFIEDBY = '"+ RECMODIFIEDBY + "',RECMODIFIEDON = '"+ RECMODIFIEDON + "' " +
                    "where CODCOLIGADA = '" + CODCOLIGADA + "' and ORIGEM = '" + ORIGEM + "' " +
                    "and IDEXTERNO = '" + IDEXTERNO + "' and INDINTERNO = '" + INDINTERNO + "'";

                conexao.cmdSql.Connection = conexao.conectarBd();
                conexao.cmdSql.CommandText = query;
                conexao.cmdSql.ExecuteNonQuery();

                conexao.desconectarBD();

            }
            catch (Exception ex)
            {
                InsertLog(CODCOLIGADA, ORIGEM, "Erro ao atualizar relacao IntegrarRetornoRM -> UpdateRelacaoID_RM_SOL \n\n" + query, ex.Message, "E");
            }
        }

        public string? ExisteRelacaoID_RM_SOL(string CODCOLIGADA, string ORIGEM, string? INDINTERNO)
        {
            try
            {
                string query = "select IDEXTERNO from ZMDPARAMSOLEXTERNALID " +
                    "where CODCOLIGADA = '" + CODCOLIGADA + "' and ORIGEM = '" + ORIGEM + "' " +
                    "and INDINTERNO = '" + INDINTERNO + "'";

                conexao.cmdSql.Connection = conexao.conectarBd();
                conexao.cmdSql.CommandText = query;
                SqlDataReader reader = conexao.cmdSql.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(reader);
                reader.Close();
                conexao.desconectarBD();

                if (dt.Rows.Count == 1)
                {
                    return dt.Rows[0]["IDEXTERNO"].ToString();
                }
                else if(dt.Rows.Count > 1)
                {
                    InsertLog(CODCOLIGADA, ORIGEM, "Existem registros duplicados em ZMDPARAMSOLEXTERNALID", query, "E");
                    return "E";
                }
                else
                {
                    return ""; //nao existe relacao
                }

            }
            catch (Exception ex)
            {
                InsertLog(CODCOLIGADA, ORIGEM, "Erro ao pesquisar relacao IntegrarRetornoRM -> ExisteRelacaoID_RM_SOL \n\n"+ query, ex.Message, "E");
                return "E";
            }
        }
    }
}
