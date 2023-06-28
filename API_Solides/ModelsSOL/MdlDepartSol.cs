namespace API_Solides.ModelsSOL
{
    public class MdlDepartSol
    {
        public string? name { get; set; }
        public string? descricao { get; set; }
        public string? employee_id { get; set; }//Id do responsável do departamento
        public string? email { get; set; }
        public string? monthly_budget { get; set; }//orçamento mensal do departamento
        public string? location { get; set; }//Local do departmamento
        public string? phone { get; set; }
        public string? fax { get; set; }
        public string ?extension { get; set; }//Ramal do departamento
    }

    public class MdlDepartSolResp
    {
        public string? id { get; set; }
        public string? name { get; set; }       
    }
}
