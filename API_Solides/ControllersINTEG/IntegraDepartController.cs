using API_Solides.ApiRM;
using API_Solides.ControllersRM;
using API_Solides.ControllersSOL;
using API_Solides.ModelsRM;
using API_Solides.ModelsSOL;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using static API_Solides.ApiRM.ApiRmParams;

namespace API_Solides.ControllersINTEG
{
    [Route("api")]
    [ApiController]
    public class IntegraDepartController : ControllerBase
    {
        ApiRmParams apipar = new ApiRmParams();
        IntegrarRetornoRM log = new IntegrarRetornoRM();
        GetApiController getsolides = new GetApiController();
        HttpClient client = new HttpClient();
        string retorno = "";

        [HttpGet]
        [Route("IntegrarDepart/{CODCOLIGADA}/{CODIGO}")]
       
        public async Task<string> IntegrarDepart(string CODCOLIGADA, string CODIGO)
        {
            var ctrlrDepartRm = new DepartController();
            var apiparams = apipar.getApiParams(CODCOLIGADA);
            if (apiparams.Count > 0)
            {
                foreach (MdlApiRmParams api in apiparams)
                {
                    CODCOLIGADA = api.CODCOLIGADA == null ? "" : api.CODCOLIGADA;
                    var departRm = ctrlrDepartRm.GetDepartRm(CODCOLIGADA, CODIGO);
                    if (departRm != null && departRm.Count > 0)
                    {
                        foreach (MdlDepartRm Depart in departRm)
                        {
                            var idDepartSol = Depart.IDEXTERNO == null ? "" : Depart.IDEXTERNO;
                            var idDepartRM = Depart.CODIGO == null ? "" : Depart.CODIGO;
                            MdlDepartSol departSol = DePara_RM_SOL(Depart, CODCOLIGADA, idDepartRM);
                            if (departSol.name != null)
                            {

                                if (Depart.ACAO == "I")
                                {
                                    var DepartNomeRM = Depart.DESCRICAO == null ? "" : Depart.DESCRICAO;
                                    retorno += await PostarDepart(api, departSol, CODCOLIGADA, idDepartRM, DepartNomeRM) + ",";

                                }
                                else if (Depart.ACAO == "U")
                                {
                                    retorno += await PutarDepart(api, departSol, CODCOLIGADA, idDepartSol, idDepartRM) + ",";
                                }
                                else
                                {
                                    retorno += "{\"id\": \"E\",\"name\":\"IntegrarDepart\"}" + ",";
                                }
                            }
                            else
                            {
                                log.InsertLog(CODCOLIGADA, "PSECAO", "Nome do departamento vazio!", "IntegrarDepart -> MdlDepartSol departSol = DePara_RM_SOL(Depart, CODCOLIGADA);\n if (departSol.name != null)", "E");
                                retorno += "{\"id\": \"E\",\"name\":\"IntegrarDepart\"}" + ",";
                            }
                        }
                    }
                    else
                    {
                        log.InsertLog(CODCOLIGADA, "PSECAO", "a consulta nao trouxe departamentos do RM", "IntegrarDepart ->  var departRm = ctrlrDepartRm.GetDepartRm(CODCOLIGADA, CODIGO);\n if (departRm != null && departRm.Count > 0)", "E");
                        retorno += "{\"id\": \"E\",\"name\":\"IntegrarDepart\"}" + ",";
                    }
                }
            }
            else
            {
                log.InsertLog(CODCOLIGADA, "PSECAO", "erro em IntegrarDepart", "IntegrarDepart -> MdlApiRmParams apiparams = apipar.getApiParams(CODCOLIGADA);\n if (apiparams.CODCOLIGADA != null)", "E");
                retorno += "{\"id\": \"E\",\"name\":\"IntegrarDepart\"}" + ","; ;//log de erro ja consistido dentro da classe ApiRmParams
            }
            
            int last = retorno.LastIndexOf(",");
            retorno = retorno.Remove(last);
            return retorno;
        }
        private MdlDepartSol DePara_RM_SOL(MdlDepartRm mdlDepart, string CODCOLIGADA, string idDepartRM)
        {
            string coligada = "";
            for (int i = 0; i < (3 - CODCOLIGADA.Length); i++)
            {
                coligada += "0";
            }
            coligada += CODCOLIGADA;
            try
            {
                MdlDepartSol DepartSols = new MdlDepartSol()
                {
                    name = coligada + "|" + idDepartRM + " - " + mdlDepart.DESCRICAO,
                    descricao = "",
                    employee_id = "",
                    email = mdlDepart.EMAIL,
                    monthly_budget = "",
                    location = mdlDepart.CIDADE,
                    phone = mdlDepart.TELEFONE,
                    fax = "",
                    extension = mdlDepart.RAMAL
                };

                return DepartSols;

            }
            catch (Exception e)
            {
                log.InsertLog(CODCOLIGADA, "PSECAO", "IntegrarDepart -> DePara_RM_SOL CODIGO : "+ idDepartRM + "  Erro ao fazer conversao de um departamento MdlDepartRm para MdlDepartSol", e.Message.ToString().Replace("'", ""), "E");
                return new MdlDepartSol();
            }
        }

        //########################### INTEGRAR ####################################
        private async Task<string> PostarDepart(MdlApiRmParams apiparams,MdlDepartSol DepartSol, string CODCOLIGADA,string idDepartRM, string DepartNomeRM)
        {
            try
            {
                client = new HttpClient();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                string url = apiparams.APIURL + "departamentos";
                string token = "Token token=" + apiparams.TOKEN;
                client.DefaultRequestHeaders.Add("Authorization", token);

                var jsonEnvio = JsonConvert.SerializeObject(DepartSol);
                var contentString = new StringContent(jsonEnvio, Encoding.UTF8, "application/json");
                contentString.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                //##############################################
                HttpResponseMessage respSol = await client.PostAsync(url, contentString);
                //##############################################

                if (respSol.IsSuccessStatusCode)
                {
                    try
                    {
                        var jsonRetorno = @respSol.Content.ReadAsStringAsync().Result;
                        if (jsonRetorno != null && jsonRetorno != "")
                        {
                            try
                            {
                                var departSolRes = JsonConvert.DeserializeObject<MdlDepartSolResp>(jsonRetorno);
                                if (departSolRes != null)
                                {
                                    var idDepartSol = departSolRes.id;
                                    log.InsertRelacaoID_RM_SOL(CODCOLIGADA, "PSECAO", idDepartSol, idDepartRM);
                                    log.InsertLog(CODCOLIGADA, "PSECAO", jsonEnvio, jsonRetorno, "A");
                                    return jsonRetorno;
                                }
                                else
                                {
                                    log.InsertLog(CODCOLIGADA, "PSECAO", jsonEnvio, jsonRetorno, "E");
                                    return "{\"id\": \"E\",\"name\":\"IntegrarDepart\"}";
                                }
                            }
                            catch (Exception e)
                            {
                                log.InsertLog(CODCOLIGADA, "PSECAO", jsonEnvio, "IntegrarDepart -> PostarDepart \n" + e.Message.ToString().Replace("'", ""), "E");
                                return "{\"id\": \"E\",\"name\":\"IntegrarDepart\"}";
                            }
                        }
                        else
                        {
                            log.InsertLog(CODCOLIGADA, "PSECAO", jsonEnvio, "IntegrarDepart -> PostarDepart -> var jsonRetorno = @respSol.Content.ReadAsStringAsync().Result;\n if (jsonRetorno != null && jsonRetorno != \"\")", "E");
                            return "{\"id\": \"E\",\"name\":\"IntegrarDepart\"}";
                        }
                    }
                    catch (Exception e)
                    {
                        log.InsertLog(CODCOLIGADA, "PSECAO", jsonEnvio, "IntegrarDepart -> PostarDepart " + e.Message.ToString().Replace("'",""), "E");
                        return "{\"id\": \"E\",\"name\":\"IntegrarDepart\"}";
                    }
                }
                else
                {
                    var jsonRetorno = respSol.Content.ReadAsStringAsync().Result;
                    var ser = JsonConvert.DeserializeObject<MdlMsgRetSolErro>(jsonRetorno);
                    if (ser == null || ser.status == "422")
                    {
                        string? depjson = getsolides.GetDepartApi(CODCOLIGADA,"0").Result;
                        var depsSolides = JsonConvert.DeserializeObject<List<MdlDepartSolResp>>(depjson);
                        if(depsSolides != null && depsSolides.Count > 0)
                        {
                            var dep = depsSolides.Where(x => x.name.ToLower().Contains(DepartNomeRM.ToLower()));
                            if (dep != null)
                            {
                                var idDepartSol = dep.FirstOrDefault();
                                if (idDepartSol != null)
                                {
                                    log.InsertRelacaoID_RM_SOL(CODCOLIGADA, "PSECAO", idDepartSol.id, idDepartRM);
                                    jsonRetorno = "{\"id\": \"" + idDepartSol.id + "\",\"name\":\"" + idDepartSol.name + "\"}";
                                    log.InsertLog(CODCOLIGADA, "PSECAO", jsonEnvio, "Registro atualizado por exeção" + "\n " + jsonRetorno, "A");
                                    return jsonRetorno;
                                }
                            }
                        } 
                    }
                    log.InsertLog(CODCOLIGADA, "PSECAO", jsonEnvio, "Id_Depart: " + idDepartRM + "\n Nome: " + DepartNomeRM + "\n " + jsonRetorno, "E");
                    return "{\"id\": \"E\",\"name\":\"IntegrarDepart\"}";
                }
            }
            catch (Exception ex)
            {
                log.InsertLog(CODCOLIGADA, "PSECAO", "IntegrarDepart -> PostarDepart " + ex.Message.Replace("'", ""), "", "E");
                return "{\"id\": \"E\",\"name\":\"IntegrarDepart\"}";
            }

        }
        //########################### FIM INTEGRAR ################################

        //########################### ATUALIZAR ####################################
        private async Task<string> PutarDepart(MdlApiRmParams apiparams, MdlDepartSol DepartSol, string CODCOLIGADA, string idDepartSol, string idDepartRM)
        {
            try
            {
                client = new HttpClient();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                string url = apiparams.APIURL + "departamentos/"+ idDepartSol;
                string token = "Token token=" + apiparams.TOKEN;
                client.DefaultRequestHeaders.Add("Authorization", token);

                var jsonEnvio = JsonConvert.SerializeObject(DepartSol);
                var contentString = new StringContent(jsonEnvio, Encoding.UTF8, "application/json");
                contentString.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                //##############################################
                HttpResponseMessage respSol = await client.PutAsync(url, contentString);
                //##############################################

                if (respSol.IsSuccessStatusCode)
                {
                    try
                    {
                        var jsonRetorno = @respSol.Content.ReadAsStringAsync().Result;
                        if (jsonRetorno != null && jsonRetorno != "")
                        { 
                            try
                            {
                                var departSolRes = JsonConvert.DeserializeObject<MdlDepartSolResp>(jsonRetorno);
                                if (departSolRes != null)
                                {
                                    log.UpdateRelacaoID_RM_SOL(CODCOLIGADA, "PSECAO", idDepartSol, idDepartRM);
                                    log.InsertLog(CODCOLIGADA, "PSECAO", jsonEnvio, jsonRetorno, "A");
                                    return jsonRetorno;
                                }
                                else
                                {
                                    log.InsertLog(CODCOLIGADA, "PSECAO", jsonEnvio, jsonRetorno, "E");
                                    return "{\"id\": \"E\",\"name\":\"IntegrarDepart\"}";
                                }
                            }
                            catch (Exception e)
                            {
                                log.InsertLog(CODCOLIGADA, "PSECAO", jsonEnvio, "IntegrarDepart -> PutarDepart \n" + e.Message.ToString().Replace("'", ""), "E");
                                return "{\"id\": \"E\",\"name\":\"IntegrarDepart\"}";
                            }
                        }
                        else
                        {
                            log.InsertLog(CODCOLIGADA, "PSECAO", jsonEnvio, "IntegrarDepart -> PutarDepart -> var jsonRetorno = @respSol.Content.ReadAsStringAsync().Result;\n if (jsonRetorno != null && jsonRetorno != \"\")", "E");
                            return "{\"id\": \"E\",\"name\":\"IntegrarDepart\"}";
                        }
                    }
                    catch (Exception e)
                    {
                        log.InsertLog(CODCOLIGADA, "PSECAO", jsonEnvio, "IntegrarDepart -> PutarDepart \n" + e.Message.ToString().Replace("'", ""), "E");
                        return "{\"id\": \"E\",\"name\":\"IntegrarDepart\"}";
                    }
                }
                else
                {
                    var jsonRetorno = respSol.Content.ReadAsStringAsync().Result;
                    var ser = JsonConvert.DeserializeObject<MdlMsgRetSolErro>(jsonRetorno);
                    log.InsertLog(CODCOLIGADA, "PSECAO", jsonEnvio, "IntegrarDepart -> PutarDepart -> id_solides: " + idDepartSol + "\n " + jsonRetorno, "E");
                    return "{\"id\": \"E\",\"name\":\"IntegrarDepart\"}";
                    //if (ser == null || ser.status != "422")
                    //{
                    //}
                }
            }
            catch (Exception ex)
            {
                log.InsertLog(CODCOLIGADA, "PSECAO", "IntegrarDepart -> PutarDepart",ex.Message.ToString().Replace("'", ""), "E");
                return "{\"id\": \"E\",\"name\":\"IntegrarDepart\"}";
            }

        }
        //########################### FIM ATUALIZAR ###############################       
    }
}
