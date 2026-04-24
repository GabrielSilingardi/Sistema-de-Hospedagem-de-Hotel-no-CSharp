using System.Text;
using DesafioProjetoHospedagem.Models;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("====================================================");
Console.WriteLine("Bem vindo ao Sistema de Hospedagem");
Console.WriteLine("====================================================");

// Cria os modelos de hóspedes e cadastra na lista de hóspedes
Reserva reserva = new Reserva();

Console.Write("Insira o número de pessoas a serem hospedadas: ");
string quantidadeDePessoas = Console.ReadLine();
reserva.CadastrarHospedes(quantidadeDePessoas);

Console.WriteLine("====================================================");
Console.WriteLine("Suítes disponíveis no momento:");
Suite suite = new Suite();

int index = 1;
foreach (var item in suite.SuitesDisponiveis())
{
    if (item.Value.Capacidade < reserva.ObterQuantidadeHospedes())
    {}
    else
    {
        Console.WriteLine($"{index}. {item.Key}, Capacidade: {item.Value.Capacidade}, Valor da Diária: {item.Value.ValorDiaria:C}");
        index += 1;
    }
}

Console.Write("\nSelecione o número correspondente da suíte: ");
string escolha = Console.ReadLine();
reserva.CadastrarSuite(escolha);

Console.WriteLine("====================================================");
Console.WriteLine("Clientes que hospedarem por mais de 10 dias terão desconto de 10%");
Console.Write("Insira a quantidade de dias em que ficarão hospedados: ");
string quantidadeDeDias = Console.ReadLine();

reserva.QuantidadeDeDias(quantidadeDeDias);

// Exibe a quantidade de hóspedes e o valor da diária
Console.WriteLine("====================================================");
Console.WriteLine("Confirmando dados...");
Console.WriteLine($"Hóspedes: {reserva.ObterQuantidadeHospedes()}");
Console.WriteLine($"Dias em hospedagem: {reserva.ObterDiasReservados()}");
Console.WriteLine($"Valor diária: {reserva.CalcularValorDiaria():C}");
Console.WriteLine($"Suite escolhida: {reserva.ObterSuiteReservada().TipoSuite}");