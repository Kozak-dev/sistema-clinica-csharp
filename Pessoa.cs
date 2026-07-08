class Pessoa
{
    public string Nome { get; set; }
    public string CPF { get; set; }

    public Pessoa(string nome, string cpf)
    {
        Nome = nome;
        CPF = cpf;
    }
}

class Medico : Pessoa
{
    public int CRM { get; set; }

    public string Especialidade { get; set; }

    public Medico(string nome, string cpf, int crm, string especialidade) : base(nome, cpf)
    {
        CRM = crm;
        Especialidade = especialidade;
    }
}

class Paciente : Pessoa
{
    public string TipoSanguineo { get; set; }

    public Paciente(string nome, string cpf, string tipoSanguineo) : base(nome, cpf)
    {
        this.TipoSanguineo = tipoSanguineo;
    }
}