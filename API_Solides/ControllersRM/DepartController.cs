using API_Solides.ApiRM;
using API_Solides.Context;
using API_Solides.ModelsRM;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace API_Solides.ControllersRM
{
    [Route("api/departrm")]
    [ApiController]
    public class DepartController : ControllerBase
    {
        IntegrarRetornoRM log = new IntegrarRetornoRM();
        [HttpGet]
        public List<MdlDepartRm> GetDepartRm(string coligada, string codigo = "")
        {
            DbContext conexao = new DbContext();
            List<MdlDepartRm> depart = new List<MdlDepartRm>();

            string compl = "";
            if (codigo != "" && codigo != "0")
            {
                compl = "AND PSECAO.CODIGO = '" + codigo + "'";
            }

            string query = "SELECT CODIGO,DESCRICAO, EMAIL, TELEFONE, RAMAL,CIDADE,ZMDPARAMSOLEXTERNALID.IDEXTERNO," +
                "CASE WHEN ZMDPARAMSOLEXTERNALID.IDEXTERNO IS NULL THEN " +
                "'I' " +
                "ELSE" +
                "'U' " +
                "END AS ACAO " +
                "FROM PSECAO LEFT JOIN ZMDPARAMSOLEXTERNALID ON ZMDPARAMSOLEXTERNALID.CODCOLIGADA = PSECAO.CODCOLIGADA " +
                "AND ZMDPARAMSOLEXTERNALID.INDINTERNO = PSECAO.CODIGO " +
                "AND ZMDPARAMSOLEXTERNALID.ORIGEM = 'PSECAO' " +
                "WHERE PSECAO.CODCOLIGADA = '" + coligada + "' " + compl; 

            try 
            { 
                conexao.cmdSql.CommandText = query;
                conexao.cmdSql.Connection = conexao.conectarBd();
                SqlDataReader reader = conexao.cmdSql.ExecuteReader();
                
                while (reader.Read())
                {
                    try
                    {
                        MdlDepartRm _depart = new MdlDepartRm()
                        {
                            CODIGO = reader["codigo"] == null ? "" : reader["codigo"].ToString(),
                            DESCRICAO = reader["descricao"] == null ? "" : reader["descricao"].ToString(),
                            EMAIL = reader["email"] == null ? "" : reader["email"].ToString(),
                            TELEFONE = reader["telefone"] == null ? "" : reader["telefone"].ToString(),
                            RAMAL = reader["ramal"] == null ? "" : reader["ramal"].ToString(),
                            CIDADE  = reader["cidade"] == null ? "" : reader["cidade"].ToString(),
                            IDEXTERNO = reader["IDEXTERNO"] == null ? "" : reader["IDEXTERNO"].ToString(),
                            ACAO = reader["ACAO"] == null ? "" : reader["ACAO"].ToString(),
                        };
                        depart.Add(_depart);
                    }
                    catch (Exception e)
                    {
                        log.InsertLog(coligada, "PSECAO", "Erro ao carregar um departamento na model MdlDepartRm", e.Message, "E");
                    }
                }

                reader.Close();
                conexao.desconectarBD();
            }
            catch (Exception e)
            {
                log.InsertLog(coligada, "PSECAO", "Erro ao trazer os departamentos do RM", e.Message.Replace("'",""), "E");
                return new List<MdlDepartRm>();
            }
            return depart;
        }   
    }
}
