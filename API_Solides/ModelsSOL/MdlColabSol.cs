namespace API_Solides.ModelsSOL
{
    public class MdlColabSol
    {
        public string? name { get; set; }
        public string? email { get; set; }
        public string? birthDate { get; set; }
        public string? gender { get; set; }
        public string? maritalStatus { get; set; }
        public string? education { get; set; }
        public string? nationality { get; set; }
        public string? birthPlace { get; set; }
        public string? fatherName { get; set; }
        public string? motherName { get; set; }
        public string? zipCode { get; set; }
        public string? neighborhood { get; set; }
        public string? city { get; set; }
        public string? stateAcronym { get; set; }
        //estado do colaborador (Sigla)
        public string? countryAcronym { get; set; }
        //país do colaborador (Sigla)
        public string? number { get; set; }
        public string? additionalInformation { get; set; }
        public string? phone { get; set; }
        public string? cellPhone { get; set; }
        public string? emergencyPhoneNumber { get; set; }
        public string? personalEmail { get; set; }
        public string? corporateEmail { get; set; }
        public string? departamentId { get; set; }
        public string? positionId { get; set; }
        public string? typeContract { get; set; }
        //########## tipo de contrato ##########
        //"CLT" "CLT + Comissão" "Comissionado" "Concursados" "Contrato" 
        //"Cooperado" "Efetivos" "Estagiário" "Estatuários" "Menor Aprendiz"
        //"Outros" "Parceiros" "Prestador de Serviço" "Sócio" "Temporário"
        //######################################
        public string? dateContract { get; set; }
        public string? contractDuration { get; set; }
        public string? contractExpirationDate { get; set; }
        public string? registration { get; set; }
        public string? salary { get; set; }
        //number <float> <= 99999999.99
        public string? workShift { get; set; }
        public string? hierarchicalLevel { get; set; }
        //#####nível hierárquico do colaborador ##########
        //"Alto" "Baixo" "Médio"
        //######################################
        public string? dateAdmission { get; set; }
        public string? idNumber { get; set; }
        public string? rg { get; set; }
        public string? data_expedicao { get; set; }
        public string? orgao_expedidor { get; set; }
        public string? cpf { get; set; }
        public string? voterRegistration { get; set; }
        public string? electoralZone { get; set; }
        public string? electoralSection { get; set; }
        public string? ctpsNum { get; set; }
        public string? ctpsSerie { get; set; }
        public string? reservist { get; set; }
        public string? nqc { get; set; }
        public string? bank { get; set; }
        public string? agency { get; set; }
        public string? checkingsAccount { get; set; }
        public string? pis { get; set; }
        public string? disabledPerson { get; set; }
        public string? typeOfSpecialNeed { get; set; }       
    }

    public class MdlColabSolResp
    {
        public string? id { get; set; }
        public string? name { get; set; }
        public string? idNumber { get; set; }
        public string? email { get; set; }
        public string? education { get; set; }
        public string? registration { get; set; }
        public string? gender { get; set; }
        public string? dateAdmission { get; set; }
        public string? dateDismissal { get; set; }
        public string? reasonDismissal { get; set; }
        public MdlColabSolRespSenior? senior { get; set; }
        public string? active { get; set; }
        public string? updated_at { get; set; }
        public MdlColabSolRespDepartament? department { get; set; }
        public MdlColabSolRespPosition? position { get; set; }
        public List<MdlColabSolRespVinculo_externos>? vinculo_externos { get; set; }
        public MdlColabSolRespUnity? unity { get; set; }
    }
    public class MdlColabSolRespSenior
    {
        public string? id { get; set; }
        public string? name { get; set; }
    }
    public class MdlColabSolRespDepartament
    {
        public string? id { get; set; }
        public string? name { get; set; }
    }
    public class MdlColabSolRespPosition
    {
        public string? id { get; set; }
        public string? name { get; set; }
        public string? minimumWage { get; set; }
        public string? briefDescription { get; set; }
        public string? activities { get; set; }
    }
    public class MdlColabSolRespVinculo_externos
    {
        public string? id { get; set; }
        public string? tipo { get; set; }
        public string? sistema { get; set; }
        public string? externo_id { get; set; }
    }
    public class MdlColabSolRespUnity
    {
        public string? name { get; set; }
    }
}