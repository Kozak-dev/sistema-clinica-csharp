class Consulta
{
    public int Id { get; set; }

    public Medico Medico { get; set; }

    public Paciente Paciente { get; set; }

    public DateTime DataHora { get; set; }

    public Receita? Receita { get ; set; }
    

    public Consulta(int id, Medico medico, Paciente paciente, DateTime dataHora)
{
    Id = id;
    Medico = medico;
    Paciente = paciente;
    DataHora = dataHora;
    Receita = null;
}

    public void MostrarConsultas()
    {
         Console.WriteLine($"=====================================FICHA DE CONSULTA=====================================");
        Console.WriteLine($"| Consulta ID: {Id}                                                                         |");
        Console.WriteLine($"| Médico: {Medico.Nome} - CRM: {Medico.CRM} - Especialidade: {Medico.Especialidade}         |");
        Console.WriteLine($"| Paciente: {Paciente.Nome} - CPF: {Paciente.CPF} - Tipo Sanguíneo: {Paciente.TipoSanguineo}|");
        Console.WriteLine($"| Data e Hora: {DataHora}                                                                   |");
        Console.WriteLine("-----------------------------\n");

    }

    public static void MostrarEspecialidadesMedico(List<Medico> medicos, string especialidadeConsulta)
    {
        foreach (var med in medicos)
    {
        if (med.Especialidade.Equals(especialidadeConsulta, StringComparison.OrdinalIgnoreCase))
                        Console.WriteLine($"Médico: {med.Nome} - CRM: {med.CRM}");
                    }
                    if (!medicos.Any(m => m.Especialidade.Equals(especialidadeConsulta, StringComparison.OrdinalIgnoreCase)))
                    {
                        Console.WriteLine("Nenhum médico encontrado com essa especialidade.");
                        return;
                    }
    }

    public static void EscolherMedico(List<Medico> medicos, int crmMedicoEscolhido, out Medico medicoEncontrado)
    {
        medicoEncontrado = null;
        foreach (var med in medicos)
        {
            if(med.CRM == crmMedicoEscolhido)
            {
                medicoEncontrado = med;
                return;
            }
        }
            if(medicoEncontrado == null)
            {
                Console.WriteLine("Médico não encontrado. Tente novamente.");
                return;
            }
    }

    public static void MostrarPacientes(List<Paciente> pacientes, string resposta)
    {
        if (resposta == "s" || resposta == "S")
                    {
                        foreach (var pac in pacientes)
                        {
                            Console.WriteLine($"Paciente: {pac.Nome} - CPF: {pac.CPF}");
                        }
                    }
                    if(resposta == "n" || resposta == "N")
                    {
                        Console.WriteLine("Ok, continuando com a marcação da consulta.");
                    }
                    else
                    {
                        Console.WriteLine("Resposta inválida. Tente novamente.");
                        return;
                    }

    }

    public static void EscolherPaciente(List<Paciente> pacientes, string cpfPacienteEscolhido, out Paciente pacienteEncontrado)
    {
        pacienteEncontrado = null;
        foreach (var pac in pacientes)
        {
            if (pac.CPF == cpfPacienteEscolhido)
            {
                pacienteEncontrado = pac;
                return;
            }
        }
        if (pacienteEncontrado == null)
        {
            Console.WriteLine("Paciente não encontrado. Tente novamente.");
            return;
        }
    }

    public static void MarcarConsulta(List<Consulta> consultas, Medico medicoEncontrado, Paciente pacienteEncontrado, DateTime dataHoraConsulta)
    {
        foreach(var cons in consultas)
        {
            if(medicoEncontrado.CRM == cons.Medico.CRM && cons.DataHora == dataHoraConsulta)
            {
                Console.WriteLine( "Horario indisponivel");
                return;
            }
            
        }
       
            int idConsulta = consultas.Count + 1;
            Consulta consulta = new Consulta(idConsulta, medicoEncontrado, pacienteEncontrado, dataHoraConsulta);
            consultas.Add(consulta);
            Console.WriteLine("Consulta marcada com sucesso!");
    }

    public static void CancelarConsulta( List<Consulta> consultas, int idConsultaCancelar )
    {
                        Consulta consultaEncontrada = null;
                        foreach (var cons in consultas)
                        {
                            if (cons.Id == idConsultaCancelar)
                            {
                                consultaEncontrada = cons;
                                Console.WriteLine(consultaEncontrada);

                            }
                             Console.WriteLine("Tem certeza que deseja excluir essa consulta? [S]/[N]");
                                string? removerConsulta = Console.ReadLine();
                                if (removerConsulta == "S" || removerConsulta == "s")
                            {
                                consultas.Remove(cons);
                                Console.WriteLine("Consulta cancelada com sucesso!");
                                break;
                            }
                            else
                            {
                                 Console.WriteLine("A consulta não foi cancelada!");
                            }

                            
                        }
                        if(consultaEncontrada == null)
                    {
                        Console.WriteLine("Consulta não encontrada");
                    }
    }
   
}