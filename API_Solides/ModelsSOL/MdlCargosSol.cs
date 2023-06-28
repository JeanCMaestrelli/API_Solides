namespace API_Solides.ModelsSOL
{
    public class MdlCargosSol
    {
        public string? name { get; set; }//nome do cargo
        public string? higher_id { get; set; }//Id do usuário responsável do cargo
        public string? cboCode { get; set; }//identificador do cargo superior
        public string? description { get; set; }//descrição do cargo
        public string? activies { get; set; }//atividades para esse cargo
        public int? minimunWage { get; set; }//Salário minimo para esse cargo
    }

    public class MdlCargosSolResp
    {
        public string? id { get; set; }
        public string? name { get; set; }
        public string? minimumWage { get; set; }
        public string? briefDescription { get; set; }//"Breve descrição"
        public string? activities { get; set; }
    }

}
