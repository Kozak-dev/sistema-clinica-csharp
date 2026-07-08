using System.ComponentModel;
using System.Data.Common;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;

namespace cPOO;

public class NewBaseType
{
    static void Main()
    {
        List<Consulta> consultas = new List<Consulta>();

        List<Medico> medicos = new List<Medico>();

        List<Paciente> pacientes = new List<Paciente>();

        List<Medicamento> medicamentos = new List<Medicamento>();

        medicamentos.Add(new Medicamento("Dipirona"));
        medicamentos.Add(new Medicamento("Paracetamol"));
        medicamentos.Add(new Medicamento("Ibuprofeno"));
        medicamentos.Add(new Medicamento("Amoxicilina"));


        while (true)
        {
            Console.WriteLine("====================Bem-vindo ao Sistema de Consultas====================");
            Console.WriteLine("Escolha uma opção:");
            Console.WriteLine("1 - Cadastrar Médico");
            Console.WriteLine("2 - Cadastrar Paciente");
            Console.WriteLine("3 - Marcar Consulta");
            Console.WriteLine("4 - Listar Consultas");
            Console.WriteLine("5 - Cancelar Consulta");
            Console.WriteLine("6 - Emitir receita ");

            Console.WriteLine("7 - Sair");
            int opcao;
            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Opção inválida. Tente novamente.");
                continue;
            }

            switch (opcao)
            {
                case 1:
                    Console.WriteLine("Digite o nome do médico:");
                    string? nomeMedico = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(nomeMedico))
                    {
                        Console.WriteLine("Nome inválido. Tente novamente.");
                        break;
                    }

                    Console.WriteLine("Digite o CPF do médico:");
                    string? cpfMedico = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(cpfMedico))
                    {
                        Console.WriteLine("CPF inválido. Tente novamente.");
                        break;
                    }

                    Console.WriteLine("Digite o CRM do médico:");
                    int crmMedico;
                    if (!int.TryParse(Console.ReadLine(), out crmMedico))
                    {
                        Console.WriteLine("CRM inválido. Tente novamente.");
                        break;
                    }

                    Console.WriteLine("Digite a especialidade do médico:");
                    string? especialidadeMedico = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(especialidadeMedico))
                    {
                        Console.WriteLine("Especialidade inválida. Tente novamente.");
                        break;
                    }

                    Medico medico = new Medico(nomeMedico, cpfMedico, crmMedico, especialidadeMedico);
                    medicos.Add(medico);
                    Console.WriteLine("Médico cadastrado com sucesso!");

                    break;

                case 2:
                    Console.WriteLine("Digite o nome do paciente:");
                    string? nomePaciente = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(nomePaciente))
                    {
                        Console.WriteLine("Nome inválido. Tente novamente.");
                        break;
                    }

                    Console.WriteLine("Digite o CPF do paciente:");
                    string? cpfPaciente = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(cpfPaciente))
                    {
                        Console.WriteLine("CPF inválido. Tente novamente.");
                        break;
                    }

                    Console.WriteLine("Digite o tipo sanguineo do paciente:");
                    string? tipoSanguineoPaciente = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(tipoSanguineoPaciente))
                    {
                        Console.WriteLine("Tipo sanguineo inválido. Tente novamente.");
                        break;
                    }

                    Paciente paciente = new Paciente(nomePaciente, cpfPaciente, tipoSanguineoPaciente);
                    pacientes.Add(paciente);
                    Console.WriteLine("Paciente cadastrado com sucesso!");


                    break;

                case 3:
                    Console.WriteLine("Digite a especialidade desejada para a consulta: ");
                    string? especialidadeConsulta = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(especialidadeConsulta))
                    {
                        Console.WriteLine("Especialidade inválida. Tente novamente.");
                        break;
                    }
                    Consulta.MostrarEspecialidadesMedico(medicos, especialidadeConsulta);
                    
                    Console.WriteLine("Digite o crm do médico escolhido: ");
                    int crmMedicoEscolhido;
                    if (!int.TryParse(Console.ReadLine(), out crmMedicoEscolhido))  
                    
                    {
                        Console.WriteLine("CRM inválido. Tente novamente.");
                        break;
                    }
 
                    Consulta.EscolherMedico(medicos, crmMedicoEscolhido, out Medico medicoEncontrado);

                    Console.WriteLine("Deseja ver a lista de pacientes cadastrados? (s/n)");
                    string? resposta = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(resposta))
                    {
                        Console.WriteLine("Resposta inválida. Tente novamente.");
                        break;
                    }
                    
                    Consulta.MostrarPacientes(pacientes, resposta);
                    
                    Console.WriteLine("Digite o CPF do paciente escolhido: ");
                    string? cpfPacienteEscolhido = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(cpfPacienteEscolhido))
                    {
                        Console.WriteLine("CPF inválido. Tente novamente.");
                        break;
                    }

                    Consulta.EscolherPaciente(pacientes, cpfPacienteEscolhido, out Paciente pacienteEncontrado);


                    Console.WriteLine("Digite a data e hora da consulta (formato: dd/MM/yyyy HH:mm): ");
                    DateTime dataHoraConsulta = Convert.ToDateTime(Console.ReadLine());


                    Consulta.MarcarConsulta(consultas, medicoEncontrado, pacienteEncontrado, dataHoraConsulta);

                    break;

                    case 4:
                    
                    if(consultas.Count == 0)
                    {
                        Console.WriteLine("Nenhuma consulta marcada.");
                        break;
                    }
                    else
                    {
                        foreach (var cons in consultas)
                        {
                            cons.MostrarConsultas();
                        }
                    }

                    break;

                    case 5:
                        Console.WriteLine("Digite o Id da consulta que deseja cancelar: ");
                        int idConsultaCancelar;
                        if (!int.TryParse(Console.ReadLine(), out idConsultaCancelar))
                        {
                            Console.WriteLine("Id inválido. Tente novamente.");
                            break;
                        }

                        Consulta.CancelarConsulta(consultas, idConsultaCancelar );
                        break;
                    
                    case 6:

                        Console.WriteLine("Digite o id da consulta: ");
                        int idDigitado;
                        if (!int.TryParse(Console.ReadLine(), out idDigitado))
                        {
                            Console.WriteLine("Id inválido. Tente novamente.");
                            break;
                        }
                    Consulta? consultaEncontrada = null;
                    foreach(var cons in consultas)
                    {
                        if(cons.Id == idDigitado)
                        {
                            consultaEncontrada = cons;
                            break;
                        }
                    }
                    if(consultaEncontrada == null)
                    {
                        Console.WriteLine("Consulta não encontrada");
                        break;
                    }
                    if (consultaEncontrada.Receita == null)
                    {
                        consultaEncontrada.Receita = new Receita();
                    }
                        while(true)
                        {
                            Console.WriteLine("Digite o nome do medicamento: ");
                            string? nomeMedicamento = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(nomeMedicamento))
                            {
                                Console.WriteLine("Medicamento inválido. Tente novamente.");
                                break;
                            }
                            consultaEncontrada.Receita.GuardarItemReceita(medicamentos, nomeMedicamento);

                            Console.WriteLine("Deseja adicionar outro medicamento na receita? [S]/[N]");
                            string? respostaMedicamento = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(respostaMedicamento))
                            {
                                Console.WriteLine("Resposta inválido. Tente novamente.");
                                break;
                            }

                            if(respostaMedicamento == "N" || respostaMedicamento == "n")
                            {
                                consultaEncontrada.Receita.MostrarReceita();
                                break;
                            }
                            if (respostaMedicamento != "S" && respostaMedicamento != "s")
                            {
                             Console.WriteLine("Resposta inválida!");
                            }
                            
                            
                        }
                        
                        

                        
                                            

                    break;

                    case 7:
                        Console.WriteLine("Saindo;");
                    return;

                   

                    default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    break;


            }
        }
    }
}

