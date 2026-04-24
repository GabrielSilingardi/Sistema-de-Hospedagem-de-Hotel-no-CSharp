namespace DesafioProjetoHospedagem.Models
{
    public class Reserva
    {
        private List<Pessoa> Hospedes { get; set; }
        private Suite Suite { get; set; }
        private int DiasReservados { get; set; }

        public Reserva() {}

        public void CadastrarHospedes(string quantidadeDePessoas)
        {
            int quantidadeDeHospedes;

            List<Pessoa> hospedes = new List<Pessoa>();
            try
            {
                quantidadeDeHospedes = int.Parse(quantidadeDePessoas);
            }
            catch (System.Exception)
            {
                throw new ArgumentException("Insira apenas números!");
            }

            if (quantidadeDeHospedes < 1 || quantidadeDeHospedes > 5)
            {
                throw new ArgumentException("A quantidade de hóspedes deve ser de 1 até 5.");
            }
            else
            {
                for (int i = 1; i <= quantidadeDeHospedes; i++)
                {
                    Pessoa pessoa = new Pessoa(nome: $"Hóspede {i}");
                    hospedes.Add(pessoa);
                }
                Hospedes = hospedes;
            }
        }

        public Dictionary<string, (int Capacidade, decimal ValorDiaria)> FiltrarCapacidadeDaSuite(Dictionary<string, (int Capacidade, decimal ValorDiaria)> suitesDisponiveis)
        {
            int quantidadeDeHospedes = ObterQuantidadeHospedes();

            var suitesFiltradas = suitesDisponiveis.Where(
                suite => suite.Value.Capacidade >= quantidadeDeHospedes
                ).ToDictionary(suite => suite.Key, suite => suite.Value);

            return suitesFiltradas;
        }

        public void CadastrarSuite(string escolha)
        {
            int suiteEscolhida;

            try
            {
                suiteEscolhida = int.Parse(escolha);
            }
            catch (System.Exception)
            {
                Console.WriteLine("Insira apenas números!");
                throw;
            }

            if (suiteEscolhida < 1 || suiteEscolhida > 4)
            {
                throw new ArgumentException("Selecione um número entre 1 e 4");
            }
            else
            {
                var suitesDisponiveis = FiltrarCapacidadeDaSuite(new Suite().SuitesDisponiveis());
                var itemEscolhido = suitesDisponiveis.ElementAt(suiteEscolhida - 1);

                Suite suite = new Suite(tipoSuite: itemEscolhido.Key, capacidade: itemEscolhido.Value.Capacidade, valorDiaria: itemEscolhido.Value.ValorDiaria);

                Suite = suite;
            }

        }

        public void QuantidadeDeDias(string quantidadeDeDias)
        {
            int diasReservados;

            try
            {
                diasReservados = int.Parse(quantidadeDeDias);
            }
            catch (System.Exception)
            {
                throw new ArgumentException("Insira apenas números!");
            }

            DiasReservados = diasReservados;
        }

        public int ObterQuantidadeHospedes()
        {
            // TODO: Retorna a quantidade de hóspedes (propriedade Hospedes)
            // *IMPLEMENTE AQUI*
            return Hospedes.Count();
        }

        public Suite ObterSuiteReservada()
        {
            return Suite;
        }

        public int ObterDiasReservados()
        {
            return DiasReservados;
        }

        public decimal CalcularValorDiaria()
        {
            // TODO: Retorna o valor da diária
            // Cálculo: DiasReservados X Suite.ValorDiaria
            // *IMPLEMENTE AQUI*
            decimal valor = DiasReservados * Suite.ValorDiaria;

            // Regra: Caso os dias reservados forem maior ou igual a 10, conceder um desconto de 10%
            // *IMPLEMENTE AQUI*
            if (DiasReservados >= 10)
            {
                valor = valor - (valor * 0.1M);
            }

            return valor;
        }
    }
}