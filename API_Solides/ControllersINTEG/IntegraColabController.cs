using API_Solides.ApiRM;
using API_Solides.ControllersRM;
using API_Solides.ModelsRM;
using API_Solides.ModelsSOL;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using static API_Solides.ApiRM.ApiRmParams;
using System.Net.Http.Headers;
using System.Text;
using API_Solides.ControllersSOL;

namespace API_Solides.ControllersINTEG
{
    [Route("api")]
    [ApiController]
    public class IntegraColabController : ControllerBase
    {
        ApiRmParams apipar = new ApiRmParams();
        IntegrarRetornoRM log = new IntegrarRetornoRM();
        GetApiController getsolides = new GetApiController();
        HttpClient client = new HttpClient();

        string retorno = "";

        [HttpGet]
        [Route("IntegrarColab/{CODCOLIGADA}/{CODIGO}")]
        public async Task<string> IntegrarColabs(string CODCOLIGADA,string CODIGO)
        {

            var ctrlrColabRm = new ColabController();
            var apiparams = apipar.getApiParams(CODCOLIGADA);
            if (apiparams.Count > 0)
            {
                foreach (MdlApiRmParams api in apiparams)
                {
                    CODCOLIGADA = api.CODCOLIGADA == null ? "" : api.CODCOLIGADA;
                    var colabRm = ctrlrColabRm.GetColabRm(CODCOLIGADA, CODIGO, api.DATAULTIMAINT == null ? "" : api.DATAULTIMAINT);
                    if (colabRm != null && colabRm.Count > 0)
                    {
                        foreach (MdlColabRm Colab in colabRm)
                        {
                            var colabSol = DePara_RM_SOL(Colab, CODCOLIGADA);
                            if (colabSol.name != null && colabSol.email != null)
                            {
                                if (Colab.ID_Colaborador == null || Colab.ID_Colaborador == "")
                                {
                                    var idColabRM = Colab.CHAPA == null ? "" : Colab.CHAPA;
                                    var NomeColabRM = Colab.NOME == null ? "" : Colab.NOME;
                                    retorno += await PostarColaboradores(api, colabSol, CODCOLIGADA, idColabRM, NomeColabRM) + ",";
                                }
                                else
                                {
                                    var idColabSol = Colab.ID_Colaborador;
                                    var idColabRM = Colab.CHAPA == null ? "" : Colab.CHAPA;
                                    retorno += await PutarColaboradores(api, colabSol, CODCOLIGADA, idColabSol, idColabRM) + ",";
                                }
                            }
                            else
                            {
                                if (colabSol.name == null)
                                {
                                    log.InsertLog(CODCOLIGADA, "PFUNC", "O NOME do COLABORADOR esta vazio!", "IntegrarColabs -> var colabSol = DePara_RM_SOL(Colab, CODCOLIGADA);\n if (colabSol.name != null && colabSol.email != null)", "E");
                                    retorno += "{\"id\": \"E\",\"name\":\"IntegrarColabs\"}" + ",";
                                }
                                if (colabSol.email == null)
                                {
                                    log.InsertLog(CODCOLIGADA, "PFUNC", "O EMAIL do COLABORADOR esta vazio!", "IntegrarColabs -> var colabSol = DePara_RM_SOL(Colab, CODCOLIGADA);\n if (colabSol.name != null && colabSol.email != null)", "E");
                                    retorno += "{\"id\": \"E\",\"name\":\"IntegrarColabs\"}" + ",";
                                }
                            }
                        }
                    }
                    else
                    {
                        log.InsertLog(CODCOLIGADA, "PFUNC", "A consulta nao trouxe COLABORADORES do RM", "IntegrarColabs -> var colabRm = ctrlrColabRm.GetColabRm(CODCOLIGADA, CODIGO);\n if (colabRm != null && colabRm.Count > 0)", "E");
                        retorno += "{\"id\": \"E\",\"name\":\"IntegrarColabs\"}" + ",";
                    }
                    apipar.UpdateApiParams(CODCOLIGADA);
                }
                
            }
            else
            {
                log.InsertLog(CODCOLIGADA, "PFUNC", "erro em IntegrarColabs", "IntegrarColabs -> MdlApiRmParams apiparams = apipar.getApiParams(CODCOLIGADA);\n if (apiparams.CODCOLIGADA != null)", "E");
                retorno += "{\"id\": \"E\",\"name\":\"IntegrarColabs\"}" + ",";
                //log de erro ja consistido dentro da classe ApiRmParams
            }

            int last = retorno.LastIndexOf(",");
            retorno = retorno.Remove(last);
           
            return retorno;
        }
        private MdlColabSol DePara_RM_SOL(MdlColabRm mdlColabRm, string CODCOLIGADA)
        {
            string id_depart = "";
            string id_Func = "";
            bool integrar = false;

            try
            {
                if (mdlColabRm.ID_Departamento == null || mdlColabRm.ID_Departamento == "")
                {
                    id_depart = departamento(CODCOLIGADA, mdlColabRm.CODSECAO == null ? "" : mdlColabRm.CODSECAO);
                    if(id_depart != "E")
                    {
                        integrar = true;
                    }
                }
                else
                {
                    id_depart = mdlColabRm.ID_Departamento;
                    integrar = true;
                }

                if (integrar)
                {
                    if (mdlColabRm.ID_Funcao == null || mdlColabRm.ID_Funcao == "")
                    {
                        id_Func = cargo(CODCOLIGADA, mdlColabRm.CODFUNCAO == null ? "" : mdlColabRm.CODFUNCAO);
                        if (id_Func != "E")
                        {
                            integrar = true;
                        }
                        else
                        {
                            integrar = false;
                        }        
                    }
                    else
                    {
                        id_Func = mdlColabRm.ID_Funcao;
                        integrar = true;
                    }
                }

                if (integrar)
                {
                    MdlColabSol Colab = new MdlColabSol()
                    {
                        //required
                        name = mdlColabRm.NOME == null ? "" : mdlColabRm.NOME,
                        //required
                        email = mdlColabRm.EMAIL == null ? "" : mdlColabRm.EMAIL.Trim(),//****VAI DA MERDA ISSO AQUI
                        birthDate = mdlColabRm.DTNASCIMENTO == null ? "" : Convert.ToDateTime(mdlColabRm.DTNASCIMENTO).ToString(),
                        gender = mdlColabRm.SEXO == null ? "" : mdlColabRm.SEXO,
                        maritalStatus = mdlColabRm.ESTADO_CIVIL == null ? "" : mdlColabRm.ESTADO_CIVIL,
                        education = mdlColabRm.INSTRUCAO == null ? "" : escolaridade(mdlColabRm.INSTRUCAO),//passou
                        nationality = mdlColabRm.NACIONALIDADE == null ? "" : mdlColabRm.NACIONALIDADE,
                        birthPlace = mdlColabRm.NATURALIDADE == null ? "" : mdlColabRm.NATURALIDADE,
                        fatherName = mdlColabRm.PAI == null ? "" : mdlColabRm.PAI,
                        motherName = mdlColabRm.MAE == null ? "" : mdlColabRm.MAE,
                        zipCode = mdlColabRm.CEP == null ? "" : mdlColabRm.CEP.Trim(),
                        neighborhood = mdlColabRm.BAIRRO == null ? "" : mdlColabRm.BAIRRO,
                        city = mdlColabRm.CIDADE == null ? "" : mdlColabRm.CIDADE,
                        stateAcronym = mdlColabRm.ESTADO,
                        countryAcronym = "",//****#########
                        number = mdlColabRm.NUMERO == null ? "" : mdlColabRm.NUMERO,
                        additionalInformation = mdlColabRm.COMPLEMENTO == null ? "" : mdlColabRm.COMPLEMENTO,
                        phone = mdlColabRm.TELEFONE1 == null ? "" : mdlColabRm.TELEFONE1.Trim(),
                        cellPhone = mdlColabRm.TELEFONE_EMERGENCIA == null ? "" : mdlColabRm.TELEFONE_EMERGENCIA.Trim(),
                        emergencyPhoneNumber = mdlColabRm.TELEFONE_EMERGENCIA == null ? "" : mdlColabRm.TELEFONE_EMERGENCIA.Trim(),
                        personalEmail = mdlColabRm.EMAILPESSOAL == null ? "" : mdlColabRm.EMAILPESSOAL.Trim(),
                        corporateEmail = mdlColabRm.EMAIL == null ? "" : mdlColabRm.EMAIL.Trim(),
                        departamentId = id_depart,//****#############
                        positionId = id_Func,//****################
                        typeContract = mdlColabRm.TIPOCONTRATO == null ? "" : mdlColabRm.TIPOCONTRATO,
                        dateContract = mdlColabRm.DATACONTRATO == null ? "" : Convert.ToDateTime(mdlColabRm.DATACONTRATO).ToString(),
                        contractDuration = mdlColabRm.DURACAOCONTRATO == null ? "" : mdlColabRm.DURACAOCONTRATO,
                        contractExpirationDate = mdlColabRm.VENCIMENTOCONTRATO == null ? "" : Convert.ToDateTime(mdlColabRm.VENCIMENTOCONTRATO).ToString(),
                        registration = "",//****################ matrícula do colaborador
                        salary = mdlColabRm.SALARIO == null ? "" : mdlColabRm.SALARIO,
                        workShift = mdlColabRm.TURNO == null ? "" : mdlColabRm.TURNO,
                        hierarchicalLevel = mdlColabRm.GRAUHIERARQUICO == null ? "" : mdlColabRm.GRAUHIERARQUICO,//*****
                        dateAdmission = mdlColabRm.DATACONTRATO == null ? "" : Convert.ToDateTime(mdlColabRm.DATACONTRATO).ToString(),
                        idNumber = mdlColabRm.CPF == null ? "" : mdlColabRm.CPF.Trim(),
                        rg = mdlColabRm.RG == null ? "" : mdlColabRm.RG.Trim(),
                        data_expedicao = "",//*****############# data de expedição do rg
                        orgao_expedidor = "",//*****############# orgão emissor do rg
                        cpf = mdlColabRm.CPF == null ? "" : mdlColabRm.CPF.Trim(),
                        voterRegistration = mdlColabRm.TITULOELEITOR == null ? "" : mdlColabRm.TITULOELEITOR.Trim(),
                        electoralZone = mdlColabRm.ZONATITELEITOR == null ? "" : mdlColabRm.ZONATITELEITOR.Trim(),
                        electoralSection = mdlColabRm.SECAOTITELEITOR == null ? "" : mdlColabRm.SECAOTITELEITOR.Trim(),
                        ctpsNum = mdlColabRm.CARTEIRATRAB == null ? "" : mdlColabRm.CARTEIRATRAB.Trim(),
                        ctpsSerie = mdlColabRm.SERIECARTTRAB == null ? "" : mdlColabRm.SERIECARTTRAB,
                        reservist = mdlColabRm.RESERVISTA == null ? "" : mdlColabRm.RESERVISTA.Trim(),
                        nqc = mdlColabRm.CARTMOTORISTA == null ? "" : mdlColabRm.CARTMOTORISTA.Trim(),
                        bank = mdlColabRm.BANCO == null ? "" : mdlColabRm.BANCO,
                        agency = "",//*****############# número da agência do colaborador
                        checkingsAccount = "",//****############# conta corrente do colaborador
                        pis = mdlColabRm.PISPARAFGTS == null ? "" : mdlColabRm.PISPARAFGTS.Trim(),
                        disabledPerson = mdlColabRm.PNE == "NÂO" ? "false" : "true",//****############# Portador de Necessidade
                        typeOfSpecialNeed = "",//****############# Tipo de necessidade especial
                    };

                    return Colab;
                }

                return new MdlColabSol();
            }
            catch (Exception ex)
            {
                log.InsertLog(CODCOLIGADA, "PFUNC", "IntegrarColabs -> DePara_RM_SOL Erro ao fazer conversao de um Colaborador MdlColabRm para MdlColabSol", ex.Message.Replace("'", ""), "E");
                return new MdlColabSol();
            }
        }
        private async Task<string> PostarColaboradores(MdlApiRmParams apiparams, MdlColabSol colabSol, string CODCOLIGADA, string idColabRM,string NomeColabRM)
        {
            try
            {
                client = new HttpClient();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                string url = apiparams.APIURL + "colaboradores";
                string token = "Token token=" + apiparams.TOKEN;
                client.DefaultRequestHeaders.Add("Authorization", token);

                var jsonEnvio = JsonConvert.SerializeObject(colabSol);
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
                                if (cargosSolRes != null && cargosSolRes.id != null)
                                {
                                    var idColabSol = cargosSolRes.id;
                                    log.InsertRelacaoID_RM_SOL(CODCOLIGADA, "PFUNC", idColabSol, idColabRM);
                                    log.InsertLog(CODCOLIGADA, "PFUNC", jsonEnvio.Replace("'", ""), jsonRetorno.Replace("'", ""), "A");
                                    return jsonRetorno;
                                }
                                else
                                {
                                    log.InsertLog(CODCOLIGADA, "PFUNC", jsonEnvio.Replace("'", ""), jsonRetorno.Replace("'", ""), "E");
                                    return "{\"id\": \"E\",\"name\":\"IntegrarColabs\"}";
                                }
                            }
                            catch (Exception e)
                            {
                                log.InsertLog(CODCOLIGADA, "PFUNC", jsonEnvio.Replace("'", ""), e.Message.ToString().Replace("'", ""), "E");
                                return "{\"id\": \"E\",\"name\":\"IntegrarColabs\"}";
                            }
                        }
                        else
                        {
                            log.InsertLog(CODCOLIGADA, "PFUNC", jsonEnvio.Replace("'", ""), "ERRO EM IntegrarColabs -> PostarColaboradores, A RESPOSTA DA SOLIDADES AO POST FOI VAZIA", "E");
                            return "{\"id\": \"E\",\"name\":\"IntegrarColabs\"}";
                        }
                    }
                    catch (Exception e)
                    {
                        log.InsertLog(CODCOLIGADA, "PFUNC", jsonEnvio.Replace("'", ""), "IntegrarColabs -> PostarColaboradores" + e.Message.ToString().Replace("'", ""), "E");
                        return "{\"id\": \"E\",\"name\":\"IntegrarColabs\"}";
                    }
                }
                else
                {
                    var jsonRetorno = respSol.Content.ReadAsStringAsync().Result;
                    var ser = JsonConvert.DeserializeObject<MdlMsgRetSolErro>(jsonRetorno);
                    if (ser == null || ser.status == "422")
                    {
                        string? colabjson = getsolides.GetColabSol(CODCOLIGADA,"0").Result;
                        var colabssSolides = JsonConvert.DeserializeObject<List<MdlColabSolResp>>(colabjson);
                        if (colabssSolides != null && colabssSolides.Count > 0)
                        {
                            var colab = colabssSolides.Where(x => x.name.ToLower().Contains(NomeColabRM.ToLower()));
                            if (colab != null)
                            {
                                var ColabSol = colab.FirstOrDefault();
                                if (ColabSol != null && ColabSol.id != null)
                                {
                                    log.InsertRelacaoID_RM_SOL(CODCOLIGADA, "PFUNC", ColabSol.id, idColabRM);
                                    jsonRetorno = "{\"id\": \"" + ColabSol.id + "\",\"name\":\"" + ColabSol.name + "\"}";
                                    log.InsertLog(CODCOLIGADA, "PFUNC", jsonEnvio.Replace("'", ""), "Registro atualizado por exeção" + "\n " + jsonRetorno.Replace("'", ""), "A");
                                    return jsonRetorno;
                                }
                            }
                        }
                    }
                    log.InsertLog(CODCOLIGADA, "PFUNC", jsonEnvio.Replace("'", ""), "Id_Func: " + idColabRM + "\n Nome: " + NomeColabRM + "\n " + jsonRetorno.Replace("'", ""), "E");
                    return "{\"id\": \"E\",\"name\":\"IntegrarColabs\"}";
                }
            }
            catch (Exception ex)
            {
                log.InsertLog(CODCOLIGADA, "PFUNC", "IntegrarColabs -> PostarColaboradores" + ex.Message.Replace("'", ""), "", "E");
                return "{\"id\": \"E\",\"name\":\"IntegrarColabs\"}";
            }

        }
        private async Task<string> PutarColaboradores(MdlApiRmParams apiparams, MdlColabSol colabSol, string CODCOLIGADA, string idColabSOL,string idColabRM)
        {
            try
            {
                client = new HttpClient();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                string url = apiparams.APIURL + "colaboradores/"+ idColabSOL;
                string token = "Token token=" + apiparams.TOKEN;
                client.DefaultRequestHeaders.Add("Authorization", token);

                var jsonEnvio = JsonConvert.SerializeObject(colabSol);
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
                                if (cargosSolRes != null && cargosSolRes.id != null)
                                {
                                    log.UpdateRelacaoID_RM_SOL(CODCOLIGADA, "PFUNC", idColabSOL, idColabRM);
                                    log.InsertLog(CODCOLIGADA, "PFUNC", jsonEnvio.Replace("'", ""), jsonRetorno.Replace("'", ""), "A");
                                    return jsonRetorno;
                                }
                                else
                                {
                                    log.InsertLog(CODCOLIGADA, "PFUNC", jsonEnvio.Replace("'", ""), jsonRetorno.Replace("'", ""), "E");
                                    return "{\"id\": \"E\",\"name\":\"IntegrarColabs\"}";
                                }
                            }
                            catch (Exception e)
                            {
                                log.InsertLog(CODCOLIGADA, "PFUNC", jsonEnvio.Replace("'", ""), "IntegrarColabs -> PutarColaboradores" + e.Message.ToString().Replace("'", ""), "E");
                                return "{\"id\": \"E\",\"name\":\"IntegrarColabs\"}";
                            }
                        }
                        else
                        {
                            log.InsertLog(CODCOLIGADA, "PFUNC", jsonEnvio.Replace("'", ""), "IntegrarColabs -> PutarColaboradores , A RESPOSTA DA SOLIDADES AO PUT FOI VAZIA", "E");
                            return "{\"id\": \"E\",\"name\":\"IntegrarColabs\"}";
                        }
                    }
                    catch (Exception e)
                    {
                        log.InsertLog(CODCOLIGADA, "PFUNC", jsonEnvio.Replace("'", ""), "IntegrarColabs -> PutarColaboradores " + e.Message.ToString().Replace("'", ""), "E");
                        return "{\"id\": \"E\",\"name\":\"IntegrarColabs\"}";
                    }
                }
                else
                {
                    var jsonRetorno = respSol.Content.ReadAsStringAsync().Result;
                    var ser = JsonConvert.DeserializeObject<MdlMsgRetSolErro>(jsonRetorno);
                    log.InsertLog(CODCOLIGADA, "PFUNC", jsonEnvio.Replace("'", ""), "IntegrarColabs -> PutarColaboradores -> id_solides: "+idColabSOL+"\n " + jsonRetorno.Replace("'", ""), "E");
                    return "{\"id\": \"E\",\"name\":\"IntegrarColabs\"}";
                    //if (ser == null || ser.status != "422")
                    //{
                    //}
                }
            }
            catch (Exception ex)
            {
                log.InsertLog(CODCOLIGADA, "PFUNC", ex.Message.Replace("'", ""), "IntegrarColabs -> PutarColaboradores", "E");
                return "{\"id\": \"E\",\"name\":\"IntegrarColabs\"}";
            }

        }
        private string escolaridade(string education)
        {
            string escola = education.ToLower().Replace("º", "");
            string[] palavras = escola.Split(' ');

            if (palavras.Contains("fundamental"))
            {
                if (palavras.Contains("1") || palavras.Contains("2") || palavras.Contains("3") || palavras.Contains("4") || palavras.Contains("5") || palavras.Contains("6") || 
                    palavras.Contains("7") || palavras.Contains("8") || palavras.Contains("9"))
                {
                    return "Fundamental Incompleto";
                }
                else
                {
                    return "Fundamental Completo";
                }
            }
            else if(palavras.Contains("médio") || palavras.Contains("medio"))
            {
                if (palavras.Contains("completo"))
                {
                    return "Médio Completo";
                }
                else
                {
                    return "Médio Incompleto";
                }
            }
            else if (palavras.Contains("superior"))
            {
                if (palavras.Contains("completo"))
                {
                    return "Superior Completo";
                }
                else
                {
                    return "Superior Incompleto";
                }
            }
            else if (palavras.Contains("grad."))
            {
                if (palavras.Contains("completo"))
                {
                    return "Pós Graduação";
                }
                else
                {
                    return "Superior Completo";
                }
            }
            else if (palavras.Contains("mestrado"))
            {
                if (palavras.Contains("completo"))
                {
                    return "Mestrado";
                }
                else
                {
                    return "Superior Completo";
                }
            }
            else if (palavras.Contains("dout") || palavras.Contains("doutorado") ||
            palavras.Contains("dout.") || palavras.Contains("dout.completo"))
            {
                if (palavras.Contains("completo"))
                {
                    return "Doutorado";
                }
                else if (palavras.Contains("dout.completo"))
                {
                    return "Doutorado";
                }
                else
                {
                    return "Superior Completo";
                }
            }
            else
            {
                return "Fundamental Incompleto";
            }


        }
        private string cargo(string coligada,string ID_Funcao)
        {
            var func = new IntegraCargosController();
            var codigo = func.IntegrarCargos(coligada, ID_Funcao);
            string? id_Func = "";
            var json = codigo.Result;
            MdlDepartSolResp? res = JsonConvert.DeserializeObject<MdlDepartSolResp>(json);
            if (res != null)
            {
                id_Func = res.id;
            }
            else
            {
                id_Func = "E";
            }

            return id_Func == null ? "E" : id_Func;
        }
        private string departamento(string coligada, string ID_Departamento)
        {
            var depart = new IntegraDepartController();
            var codigo = depart.IntegrarDepart(coligada, ID_Departamento);
            string? ID_Depart = "";
            var json = codigo.Result;
            MdlDepartSolResp? res = JsonConvert.DeserializeObject<MdlDepartSolResp>(json);
            if(res != null)
            {
                ID_Depart = res.id;
            }
            else
            {
                ID_Depart = "E";
            }
            
            return ID_Depart == null ? "E": ID_Depart;
        }

    }
}
