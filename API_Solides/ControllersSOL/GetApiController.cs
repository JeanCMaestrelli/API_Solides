using Microsoft.AspNetCore.Mvc;
using API_Solides.ApiRM;
using API_Solides.ModelsRM;

namespace API_Solides.ControllersSOL
{
    [Route("api")]
    [ApiController]
    public class GetApiController : ControllerBase
    {
        ApiRmParams apipar = new ApiRmParams();

        [HttpGet]
        [Route("GetColabSol")]
        public async Task<string> GetColabSol(string CODCOLIGADA,string IDSOLIDES)
        {
            string json = "";
            string codigo = "";
            if(IDSOLIDES != "0")
            {
                codigo = "/" + IDSOLIDES;
            }

            var apiparams = apipar.getApiParams(CODCOLIGADA);
            if (apiparams.Count > 0)
            {
                foreach (MdlApiRmParams api in apiparams)
                {
                    HttpClient client = new HttpClient();
                    string _url = api.APIURL + "colaboradores" + codigo;
                    string _token = "Token token=" + api.TOKEN;
                    client.DefaultRequestHeaders.Add("Authorization", _token);
                    json = await client.GetStringAsync(_url);
                }
            }
            return json;
        }

        [HttpGet]
        [Route("GetCargosSol")]
        public async Task<string> GetCargosSol(string CODCOLIGADA, string IDSOLIDES)
        {
            string json = "";
            string codigo = "";
            if (IDSOLIDES != "0")
            {
                codigo = "/" + IDSOLIDES;
            }

            var apiparams = apipar.getApiParams(CODCOLIGADA);
            if (apiparams.Count > 0)
            {
                foreach (MdlApiRmParams api in apiparams)
                {
                    HttpClient client = new HttpClient();
                    string _url = api.APIURL + "cargos" + codigo;
                    string _token = "Token token=" + api.TOKEN;
                    client.DefaultRequestHeaders.Add("Authorization", _token);
                    json = await client.GetStringAsync(_url);
                }
            }
            return json;
        }

        [HttpGet]
        [Route("GetDepartSol")]
        public async Task<string> GetDepartApi(string CODCOLIGADA, string IDSOLIDES)
        {
            string json = "";
            string codigo = "";
            if (IDSOLIDES != "0")
            {
                codigo = "/" + IDSOLIDES;
            }
            var apiparams = apipar.getApiParams(CODCOLIGADA);
            if (apiparams.Count > 0)
            {
                foreach (MdlApiRmParams api in apiparams)
                {
                    HttpClient client = new HttpClient();
                    string _url = api.APIURL + "departamentos" + codigo;
                    string _token = "Token token=" + api.TOKEN;
                    client.DefaultRequestHeaders.Add("Authorization", _token);
                    json = await client.GetStringAsync(_url);
                }
            }
            return json;
        }
    }
}
