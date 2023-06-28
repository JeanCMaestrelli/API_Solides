using API_Solides.ApiRM;
using API_Solides.Context;
using API_Solides.ModelsRM;
using API_Solides.ModelsSOL;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data;
using System.Data.SqlClient;

namespace API_Solides.ControllersRM
{
    [Route("api/getcolabrm")]
    [ApiController]
    public class ColabController : ControllerBase
    {
        IntegrarRetornoRM log = new IntegrarRetornoRM();
        [HttpGet]
        public List<MdlColabRm> GetColabRm(string CODCOLIGADA,string CHAPA,string DTULTATU)
        {
            DbContext conexao = new DbContext();
            DataTable dtColabs = new DataTable();
            List<MdlColabRm>? colabsR = new List<MdlColabRm>();
            try
            {
                string compl = "";
                if (CHAPA != "" && CHAPA != "0")
                {
                    compl = " AND INTEGCOLABSOLI.CHAPA = '" + CHAPA + "'";
                }
                if(DTULTATU != "" && DTULTATU != "0")
                {
                    DateTime data = Convert.ToDateTime(DTULTATU);
                    DTULTATU = data.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss");
                    compl += "AND ( INTEGCOLABSOLI.ACAO = 'I' or INTEGCOLABSOLI.DATA_UPDATE >= '" + DTULTATU + "' )";
                }
                string query = "select * from INTEGCOLABSOLI WHERE  INTEGCOLABSOLI.CODCOLIGADA = '" + CODCOLIGADA + "' " + compl;
                conexao.cmdSql.CommandText = query;
                conexao.cmdSql.Connection = conexao.conectarBd();
                SqlDataReader reader = conexao.cmdSql.ExecuteReader();
                dtColabs.Load(reader);
                reader.Close(); reader.Dispose(); conexao.desconectarBD();
                var json = JsonConvert.SerializeObject(dtColabs);
                if(json != null && json != "")
                {
                    colabsR = JsonConvert.DeserializeObject<List<MdlColabRm>>(json);
                    if (colabsR != null && colabsR.Count > 0)
                    {
                        return colabsR;
                    }
                    else
                    {
                        log.InsertLog(CODCOLIGADA, "INTEGCOLABSOLI", "ERRO EM GetColabRm", "ERRO AO DESERIALIZAR A CONSULTA DE COLABORADORES" +
                            "PARA A MODAL MdlColabRm ", "E");
                    }
                }
                else
                {
                    log.InsertLog(CODCOLIGADA, "INTEGCOLABSOLI", "ERRO EM GetColabRm", "ERRO AO SERIALIZAR A CONSULTA DE COLABORADORES" +
                            "PARA A MODAL MdlColabRm ", "E");
                    return colabsR;
                }
            }
            catch(Exception ex)
            {
                log.InsertLog(CODCOLIGADA, "INTEGCOLABSOLI", "ERRO EM GetColabRm", ex.Message.ToString().Replace("'",""), "E");
                return new List<MdlColabRm>();
            }

            return new List<MdlColabRm>();
        }
    }
}
