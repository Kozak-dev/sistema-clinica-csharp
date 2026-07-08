using System.Data.Common;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;

class Receita
{
    public int Id { get; set; }

    public List<ItemReceita> ItemReceitas { set; get; }


    public Receita()
    {
        ItemReceitas = new List<ItemReceita>();
    }

    public void GuardarItemReceita(List<Medicamento> medicamentos, string nomeMedicamento)
    {
       Medicamento? medicamentoEncontrado = null;
                        foreach(Medicamento medi in medicamentos)
                    {
                        if(medi.Nome == nomeMedicamento)
                        {
                            medicamentoEncontrado = medi;
                            
                            Console.WriteLine("Digite a dosagem do medicamento, formato = [dosagem] comprimido:");
                            int dosagemReceita;
                            if (!int.TryParse(Console.ReadLine(), out dosagemReceita))
                        {
                            Console.WriteLine("Dosagem inválido. Tente novamente.");
                            break;
                        }
                            Console.WriteLine("Digite o horario, formato [horario ] em [horario] horas: ");
                            int horarioReceita;
                            if (!int.TryParse(Console.ReadLine(), out horarioReceita))
                        {
                            Console.WriteLine("Horario inválido. Tente novamente.");
                            break;
                        }
                            Console.WriteLine("Digite a duração, formato de [Duração] horas:");
                            int duraçãoReceita;
                            if (!int.TryParse(Console.ReadLine(), out duraçãoReceita))
                        {
                            Console.WriteLine("Horario inválido. Tente novamente.");
                            break;
                        }

                        ItemReceita itemReceita = new ItemReceita(medicamentoEncontrado, dosagemReceita, horarioReceita, duraçãoReceita);
                        ItemReceitas.Add(itemReceita);
                        return;
                        
                        }
                    
                    }
                    if(medicamentoEncontrado == null)
                    {
                    Console.WriteLine("Medicamento não encontrado");
                    }

    }
 public void MostrarReceita()
{
    Console.WriteLine("\n========== RECEITA MÉDICA ==========\n");

    foreach (var item in ItemReceitas)
    {
        Console.WriteLine($"Medicamento : {item.Medicamento.Nome}");
        Console.WriteLine($"Dosagem     : {item.Dosagem}");
        Console.WriteLine($"Horário     : {item.Horario}");
        Console.WriteLine($"Duração     : {item.Duração}");
        Console.WriteLine();
    }
}
}



class Medicamento
{
    public string Nome { get; set; }

    public Medicamento(string nome)
    {
        Nome = nome;
    }
}

class ItemReceita
{
    public  Medicamento Medicamento {set; get;}
    public int Dosagem { set; get; }
    public int  Horario { set; get; }
    public int Duração { set; get; }

    public ItemReceita( Medicamento medicamento, int dosagem, int horario, int duração)
    {
        
        Medicamento = medicamento;
        Dosagem = dosagem;
        Horario = horario;
        Duração = duração;
    }

    public void MostrarItem()
{
    Console.WriteLine($"Medicamento: {Medicamento.Nome}");
    Console.WriteLine($"Dosagem: {Dosagem}");
    Console.WriteLine($"Horário: {Horario}");
    Console.WriteLine($"Duração: {Duração}");
}

}