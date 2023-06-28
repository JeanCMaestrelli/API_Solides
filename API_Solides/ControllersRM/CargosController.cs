using API_Solides.ApiRM;
using API_Solides.Context;
using API_Solides.ModelsRM;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace API_Solides.ControllersRM
{
    [Route("api/getcargosrm")]
    [ApiController]
    public class CargosController : ControllerBase
    {
        IntegrarRetornoRM log = new IntegrarRetornoRM();

        [HttpGet]
        public List<MdlCargosRm> GetCargosRm(string coligada,string codigo="")
        {
            DbContext conexao = new DbContext();
            List<MdlCargosRm> cargos = new List<MdlCargosRm>();

            string compl = "";
            if(codigo!="" && codigo != "0")
            {
                compl = "AND PFUNCAO.CODIGO = '" + codigo + "'";
            }

            string query = "SELECT CODIGO, NOME, CBO2002, DESCRICAO, DESCRICAOPPP as ATIVIDADES, ZMDPARAMSOLEXTERNALID.IDEXTERNO," +
                "CASE WHEN ZMDPARAMSOLEXTERNALID.IDEXTERNO IS NULL THEN "+
                "'I' " +
                "ELSE " +
                "'U' " +
                "END AS ACAO " +
                "FROM PFUNCAO " +
                "LEFT JOIN ZMDPARAMSOLEXTERNALID ON ZMDPARAMSOLEXTERNALID.CODCOLIGADA = PFUNCAO.CODCOLIGADA " +
                "AND ZMDPARAMSOLEXTERNALID.INDINTERNO = PFUNCAO.CODIGO " +
                "AND ZMDPARAMSOLEXTERNALID.ORIGEM = 'PFUNCAO' " +
                " WHERE PFUNCAO.CODCOLIGADA = '" + coligada + "' " + compl;

            try
            { 
                conexao.cmdSql.CommandText = query;
                conexao.cmdSql.Connection = conexao.conectarBd();
                SqlDataReader reader = conexao.cmdSql.ExecuteReader();

                while (reader.Read())
                {
                    try
                    {
                        MdlCargosRm _CARGOS = new MdlCargosRm()
                        {
                            CODIGO = reader["CODIGO"] == null ? "" : reader["CODIGO"].ToString(),
                            NOME = reader["NOME"] == null ? "" : reader["NOME"].ToString(),
                            CBO2002 = reader["CBO2002"] == null ? "" : reader["CBO2002"].ToString(),
                            DESCRICAO = reader["DESCRICAO"] == null ? "" : reader["DESCRICAO"].ToString(),
                            ATIVIDADES = reader["ATIVIDADES"] == null ? "" : reader["ATIVIDADES"].ToString(),
                            IDEXTERNO = reader["IDEXTERNO"] == null ? "" : reader["IDEXTERNO"].ToString(),
                            ACAO = reader["ACAO"] == null ? "" : reader["ACAO"].ToString(),
                        };
                        cargos.Add(_CARGOS);
                    }
                    catch (Exception e)
                    {
                        log.InsertLog(coligada, "PFUNCAO", "Erro ao carregar um cargo na model MdlCargosRM", e.Message, "E");
                    }
                   
                }
                reader.Close();
                conexao.desconectarBD();
            }
            catch (Exception e)
            {
                log.InsertLog(coligada, "PFUNCAO", "Erro ao trazer os cargos do RM", e.Message.Replace("'",""), "E");
                return new List<MdlCargosRm>();
            }

            return cargos;
        }
    }
}
