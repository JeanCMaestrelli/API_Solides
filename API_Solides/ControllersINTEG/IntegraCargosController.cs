using API_Solides.ApiRM;
using Microsoft.AspNetCore.Mvc;
using API_Solides.ControllersRM;
using API_Solides.ModelsRM;
using API_Solides.ModelsSOL;
using System.Text;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using static API_Solides.ApiRM.ApiRmParams;
using API_Solides.ControllersSOL;

namespace API_Solides.ControllersINTEG
{
    [Route("api")]
    [ApiController]
    public class IntegraCargosController : ControllerBase
    {
        ApiRmParams apipar = new ApiRmParams();
        IntegrarRetornoRM log = new IntegrarRetornoRM();
        GetApiController getsolides = new GetApiController();
        HttpClient client = new HttpClient();
        string retorno = "";

        [HttpGet]
        [Route("IntegrarCargos/{CODCOLIGADA}/{CODIGO}")]
       
        public async Task<string> IntegrarCargos(string CODCOLIGADA, string CODIGO)
        {         
            var ctrlrCargosRm = new CargosController();
            var apiparams = apipar.getApiParams(CODCOLIGADA);
            if (apiparams.Count > 0)
            {
                foreach (MdlApiRmParams api in apiparams)
                {
                    CODCOLIGADA = api.CODCOLIGADA == null ? "" : api.CODCOLIGADA;
                    var cargosRm = ctrlrCargosRm.GetCargosRm(CODCOLIGADA, CODIGO);
                    if (cargosRm != null && cargosRm.Count > 0)
                    {
                        foreach (MdlCargosRm Cargos in cargosRm)
                        {
                            var idCargoSol = Cargos.IDEXTERNO == null ? "" : Cargos.IDEXTERNO;
                            var idCargoRM = Cargos.CODIGO == null ? "" : Cargos.CODIGO;

                            var cargosSol = DePara_RM_SOL(Cargos, CODCOLIGADA, idCargoRM);
                            if (cargosSol.name != null)
                            {
                                if (Cargos.ACAO == "I")
                                {
                                    var CargoNomeRM = Cargos.NOME == null ? "" : Cargos.NOME;
                                    retorno += await PostarCargos(api, cargosSol, CODCOLIGADA, idCargoRM, CargoNomeRM) + ",";
                                }
                                else if (Cargos.ACAO == "U")
                                {

                                    retorno += await PutarCargos(api, cargosSol, CODCOLIGADA, idCargoSol, idCargoRM) + ",";
                                }
                                else
                                {
                                    retorno += "{\"id\": \"E\",\"name\":\"IntegrarCargos\"}" + ",";
                                }
                            }
                            else
                            {
                                log.InsertLog(CODCOLIGADA, "PFUNCAO", "nome do cargo vazio!", "IntegrarCargos -> var cargosSol = DePara_RM_SOL(Cargos, CODCOLIGADA);\n if (cargosSol.name != null)", "E");
                                retorno += "{\"id\": \"E\",\"name\":\"IntegrarCargos\"}" + ",";
                            }
                        }
                    }
                    else
                    {
                        log.InsertLog(CODCOLIGADA, "PFUNCAO", "a consulta nao trouxe cargos do RM", "IntegrarCargos -> var cargosRm = ctrlrCargosRm.GetCargosRm(CODCOLIGADA, CODIGO);\n if (cargosRm != null && cargosRm.Count > 0) ", "E");
                        retorno += "{\"id\": \"E\",\"name\":\"IntegrarCargos\"}" + ",";
                    }
                }
            }
            else
            {
                log.InsertLog(CODCOLIGADA, "PFUNCAO", "erro em IntegrarCargos", "IntegrarCargos -> MdlApiRmParams apiparams = apipar.getApiParams(CODCOLIGADA);\n if (apiparams.CODCOLIGADA != null)", "E");
                retorno += "{\"id\": \"E\",\"name\":\"IntegrarCargos\"}" + ",";
                //log de erro ja consistido dentro da classe ApiRmParams
            }

            int last = retorno.LastIndexOf(",");
            retorno = retorno.Remove(last);
            return retorno;
        }
        private MdlCargosSol DePara_RM_SOL(MdlCargosRm mdlCargos, string CODCOLIGADA,string idCargoRM)
        {
            string coligada = "";
            for (int i=0 ; i < (3-CODCOLIGADA.Length) ; i++)
            {
                coligada += "0";
            }
            coligada += CODCOLIGADA;
            try
            {
                MdlCargosSol CargosSols = new MdlCargosSol()
                {
                    higher_id = "",
                    name = coligada+"|"+ idCargoRM + " - " + mdlCargos.NOME,
                    cboCode = mdlCargos.CBO2002,
                    description = mdlCargos.DESCRICAO,
                    activies = mdlCargos.ATIVIDADES,
                    minimunWage = 0,
                };

                return CargosSols;

            }
            catch (Exception e)
            {
                log.InsertLog(CODCOLIGADA, "PFUNCAO", "IntegrarCargos -> DePara_RM_SOL CODIGO: "+ idCargoRM + " Erro ao fazer conversao de um cargo MdlCargosRm para MdlCargosSol", e.Message.ToString().Replace("'", ""), "E");
                return new MdlCargosSol();
            }
        }

        //########################### INTEGRAR ####################################
        private async Task<string> PostarCargos(MdlApiRmParams apiparams,MdlCargosSol CargosSol, string CODCOLIGADA,string idCargoRM,string CargoNomeRM)
        {
            try
            {
                client = new HttpClient();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                string url = apiparams.APIURL + "cargos";
                string token = "Token token=" + apiparams.TOKEN;
                client.DefaultRequestHeaders.Add("Authorization", token);

                var jsonEnvio = JsonConvert.SerializeObject(CargosSol);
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
                                var cargosSolRes = JsonConvert.DeserializeObject<MdlCargosSolResp>(jsonRetorno);
                                if (cargosSolRes != null)
                                {
                                    var idCargoSol = cargosSolRes.id;
                                    log.InsertRelacaoID_RM_SOL(CODCOLIGADA, "PFUNCAO", idCargoSol, idCargoRM);
                                    log.InsertLog(CODCOLIGADA, "PFUNCAO", jsonEnvio.Replace("'", ""), jsonRetorno.Replace("'",""), "A");
                                    return jsonRetorno;
                                }
                                else
                                {
                                    log.InsertLog(CODCOLIGADA, "PFUNCAO", jsonEnvio.Replace("'", ""), jsonRetorno.Replace("'", ""), "E");
                                    return "{\"id\": \"E\",\"name\":\"IntegrarCargos\"}";
                                }
                            }
                            catch (Exception e)
                            {
                                log.InsertLog(CODCOLIGADA, "PFUNCAO", jsonEnvio.Replace("'", ""), "IntegrarCargos -> PostarCargos " + e.Message.ToString().Replace("'", ""), "E");
                                return "{\"id\": \"E\",\"name\":\"IntegrarCargos\"}";
                            }
                        }
                        else
                        {
                            log.InsertLog(CODCOLIGADA, "PFUNCAO", jsonEnvio.Replace("'", ""), "IntegrarCargos -> PostarCargos -> var jsonRetorno = @respSol.Content.ReadAsStringAsync().Result;\n if (jsonRetorno != null && jsonRetorno != \"\")", "E");
                            return "{\"id\": \"E\",\"name\":\"IntegrarCargos\"}";
                        }
                    }
                    catch (Exception e)
                    {
                        log.InsertLog(CODCOLIGADA, "PFUNCAO", jsonEnvio.Replace("'", ""), "IntegrarCargos -> PostarCargos " + e.Message.ToString().Replace("'",""), "E");
                        return "{\"id\": \"E\",\"name\":\"IntegrarCargos\"}";
                    }
                }
                else
                {
                    var jsonRetorno = respSol.Content.ReadAsStringAsync().Result;
                    var ser = JsonConvert.DeserializeObject<MdlMsgRetSolErro>(jsonRetorno);
                    if (ser == null || ser.status == "422")
                    {
                        string? cargosjson = getsolides.GetCargosSol(CODCOLIGADA, "0").Result;
                        var cargosSolides = JsonConvert.DeserializeObject<List<MdlCargosSolResp>>(cargosjson);
                        if (cargosSolides != null && cargosSolides.Count > 0)
                        {
                            var cargo = cargosSolides.Where(x => x.name.ToLower().Contains(CargoNomeRM.ToLower().Trim()));
                            if (cargo != null)
                            {
                                var CargoSol = cargo.FirstOrDefault();
                                if (CargoSol != null)
                                {
                                    log.InsertRelacaoID_RM_SOL(CODCOLIGADA, "PFUNCAO", CargoSol.id, idCargoRM);
                                    jsonRetorno = "{\"id\": \"" + CargoSol.id + "\",\"name\":\"" + CargoSol.name + "\"}";
                                    log.InsertLog(CODCOLIGADA, "PFUNCAO", jsonEnvio.Replace("'", ""), "Registro atualizado por exeção"+ "\n "+ jsonRetorno.Replace("'", ""), "A");
                                    return jsonRetorno;
                                }
                            }
                        }
                    }
                    log.InsertLog(CODCOLIGADA, "PFUNCAO", jsonEnvio.Replace("'", ""), "Id_Cargo: " + idCargoRM + "\n Nome: " + CargoNomeRM + "\n " + jsonRetorno.Replace("'", ""), "E");
                    return "{\"id\": \"E\",\"name\":\"IntegrarCargos\"}";
                }
            }
            catch (Exception ex)
            {
                log.InsertLog(CODCOLIGADA, "PFUNCAO", "IntegrarCargos -> PostarCargos " + ex.Message.Replace("'", ""), "", "E");
                return "{\"id\": \"E\",\"name\":\"IntegrarCargos\"}";
            }

        }
        //########################### FIM INTEGRAR ################################

        //########################### ATUALIZAR ####################################
        private async Task<string> PutarCargos(MdlApiRmParams apiparams, MdlCargosSol CargosSol, string CODCOLIGADA, string idCargoSol,string idCargoRM)
        {
            try
            {
                client = new HttpClient();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                string url = apiparams.APIURL + "cargos/"+ idCargoSol;
                string token = "Token token=" + apiparams.TOKEN;
                client.DefaultRequestHeaders.Add("Authorization", token);

                var jsonEnvio = JsonConvert.SerializeObject(CargosSol);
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
                                var cargosSolRes = JsonConvert.DeserializeObject<MdlCargosSolResp>(jsonRetorno);
                                if (cargosSolRes != null)
                                {
                                    log.UpdateRelacaoID_RM_SOL(CODCOLIGADA, "PFUNCAO", idCargoSol, idCargoRM);
                                    log.InsertLog(CODCOLIGADA, "PFUNCAO", jsonEnvio.Replace("'", ""), jsonRetorno.Replace("'", ""), "A");
                                    return jsonRetorno;
                                }
                                else
                                {
                                    log.InsertLog(CODCOLIGADA, "PFUNCAO", jsonEnvio.Replace("'", ""), jsonRetorno.Replace("'", ""), "E");
                                    return "{\"id\": \"E\",\"name\":\"IntegrarCargos\"}";
                                }
                            }
                            catch (Exception e)
                            {
                                log.InsertLog(CODCOLIGADA, "PFUNCAO", jsonEnvio.Replace("'", ""), "IntegrarCargos -> PutarCargos " + e.Message.ToString().Replace("'", ""), "E");
                                return "{\"id\": \"E\",\"name\":\"IntegrarCargos\"}";
                            }                            
                        }
                        else
                        {
                            log.InsertLog(CODCOLIGADA, "PFUNCAO", jsonEnvio.Replace("'", ""), "IntegrarCargos -> PutarCargos -> var jsonRetorno = @respSol.Content.ReadAsStringAsync().Result;\n if (jsonRetorno != null && jsonRetorno != \"\")", "E");
                            return "{\"id\": \"E\",\"name\":\"IntegrarCargos\"}";
                        }
                    }
                    catch (Exception e)
                    {
                        log.InsertLog(CODCOLIGADA, "PFUNCAO", jsonEnvio.Replace("'", ""), "IntegrarCargos -> PutarCargos " + e.Message.ToString().Replace("'", ""), "E");
                        return "{\"id\": \"E\",\"name\":\"IntegrarCargos\"}";
                    }
                }
                else
                {
                    var jsonRetorno = respSol.Content.ReadAsStringAsync().Result;
                    var ser = JsonConvert.DeserializeObject<MdlMsgRetSolErro>(jsonRetorno);
                    log.InsertLog(CODCOLIGADA, "PFUNCAO", jsonEnvio.Replace("'", ""), "IntegrarCargos -> PutarCargos -> id_solides: " + idCargoSol + "\n " + jsonRetorno.Replace("'", ""), "E");
                    return "{\"id\": \"E\",\"name\":\"IntegrarCargos\"}";
                    //if (ser == null || ser.status != "422")
                    //{
                    //}
                }
            }
            catch (Exception ex)
            {
                log.InsertLog(CODCOLIGADA, "PFUNCAO", "IntegrarCargos -> PutarCargos " + ex.Message.Replace("'", ""), "", "E");
                return "{\"id\": \"E\",\"name\":\"IntegrarCargos\"}";
            }

        }
        //########################### FIM ATUALIZAR ###############################       
    }
 }
