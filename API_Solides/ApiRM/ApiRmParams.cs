using System.Data;
using System.Data.SqlClient;
using System.Numerics;
using API_Solides.Context;
using API_Solides.ModelsRM;

namespace API_Solides.ApiRM
{
    public class ApiRmParams
    {
        DbContext conexao = new DbContext();
        IntegrarRetornoRM log = new IntegrarRetornoRM();
        string glob_coligada = "";
        public List<MdlApiRmParams> getApiParams(string CODCOLIGADA)
        {
            glob_coligada = CODCOLIGADA;

            try 
            {
                DbContext conexao = new DbContext();
                List<MdlApiRmParams> ApiRmPar = new List<MdlApiRmParams>();

                string compl = "";
                if (CODCOLIGADA != "" && CODCOLIGADA != "0")
                {
                    compl = " where CODCOLIGADA='" + CODCOLIGADA + "'";
                }
                string query = "SELECT * FROM ZMDPARAMSOLIDES" + compl;

                conexao.cmdSql.CommandText = query;
                conexao.cmdSql.Connection = conexao.conectarBd();
                SqlDataReader Sreader = conexao.cmdSql.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(Sreader);
                if (dt.Rows.Count >= 1)
                {
                    foreach (DataRow reader in dt.Rows)
                    {
                        MdlApiRmParams Api = new MdlApiRmParams()
                        {
                            CODCOLIGADA = reader["CODCOLIGADA"] == null ? "" : reader["CODCOLIGADA"].ToString(),
                            TOKEN = reader["TOKEN"] == null ? "" : reader["TOKEN"].ToString(),
                            APIURL = reader["APIURL"] == null ? "" : reader["APIURL"].ToString(),
                            DATAINICIAL = reader["DATAINICIAL"] == null ? "" : reader["DATAINICIAL"].ToString(),
                            DATAULTIMAINT = reader["DATAULTIMAINT"] == null ? "" : reader["DATAULTIMAINT"].ToString(),
                            INTFUNCIONARIO = reader["INTFUNCIONARIO"] == null ? "" : reader["INTFUNCIONARIO"].ToString(),
                            INTSECAO = reader["INTSECAO"] == null ? "" : reader["INTSECAO"].ToString(),
                            INTFUNCAO = reader["INTFUNCAO"] == null ? "" : reader["INTFUNCAO"].ToString(),
                            INTDEMISSAO = reader["INTDEMISSAO"] == null ? "" : reader["INTDEMISSAO"].ToString(),
                            IDOCORRENCIA = reader["IDOCORRENCIA"] == null ? "" : reader["IDOCORRENCIA"].ToString(),
                            INTOCORRENCIAS = reader["INTOCORRENCIAS"] == null ? "" : reader["INTOCORRENCIAS"].ToString(),
                            RECCREATEDBY = reader["RECCREATEDBY"] == null ? "" : reader["RECCREATEDBY"].ToString(),
                            RECCREATEDON = reader["RECCREATEDON"] == null ? "" : reader["RECCREATEDON"].ToString(),
                            RECMODIFIEDBY = reader["RECMODIFIEDBY"] == null ? "" : reader["RECMODIFIEDBY"].ToString(),
                            RECMODIFIEDON = reader["RECMODIFIEDON"] == null ? "" : reader["RECMODIFIEDON"].ToString(),
                        };

                        ApiRmPar.Add(Api);
                    }
                }
                else if(dt.Rows.Count == 0)
                {
                    log.InsertLog(glob_coligada, "PFUNCAO", "A consulta de parametros de acesso a Solides não trouxe registros","", "E");
                }
                //else if (dt.Rows.Count > 1 )
                //{
                //    log.InsertLog(glob_coligada, "PFUNCAO", "A consulta de parametros de acesso a Solides trouxe "+ dt.Rows.Count + " registros, o correto e 1", "", "E");
                //}

                conexao.desconectarBD();
                return ApiRmPar;
            }
            catch (Exception ex) 
            {
                log.InsertLog(glob_coligada, "PFUNCAO", "Erro ao trazer do RM os parametros de acesso a Solides", ex.Message.Replace("'", ""), "E");
                return new List<MdlApiRmParams>();
            }
        }

        public void UpdateApiParams(string CODCOLIGADA)
        {
           string hoje = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day +
                    " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second;
            string query = "update ZMDPARAMSOLIDES set DATAULTIMAINT = '" + hoje + "' where CODCOLIGADA = '" + CODCOLIGADA + "'";
            try
            {              
                conexao.cmdSql.Connection = conexao.conectarBd();
                conexao.cmdSql.CommandText = query;
                conexao.cmdSql.ExecuteNonQuery();
                conexao.desconectarBD();
            }
            catch (Exception ex)
            {
                log.InsertLog(CODCOLIGADA, "ZMDPARAMSOLIDES", "Erro ao atualizar data de integração ApiRmParams -> UpdateApiParams \n\n" + query, ex.Message.ToString().Replace("'","'"), "E");
            }
        }

        public class MdlMsgRetSolErro
        {
            public string? status { get; set; }
            public string? messages { get; set; }
        }


    }
}