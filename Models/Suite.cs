namespace DesafioProjetoHospedagem.Models
{
    public class Suite
    {
        public Suite() { }

        public Dictionary<string, (int Capacidade, decimal ValorDiaria)> SuitesDisponiveis()
        {
            Dictionary<string, (int Capacidade, decimal ValorDiaria)> suites = new Dictionary<string, (int, decimal)>()
            {
                {"Individual", (1, 250.5m)},
                {"Standard", (2, 400.5m)},
                {"Premium", (3, 500.5m)},
                {"Luxo", (5, 650.5m)}
            };

            return suites;

        }

        public Suite(string tipoSuite, int capacidade, decimal valorDiaria)
        {
            TipoSuite = tipoSuite;
            Capacidade = capacidade;
            ValorDiaria = valorDiaria;
        }

        public string TipoSuite { get; set; }
        public int Capacidade { get; set; }
        public decimal ValorDiaria { get; set; }
    }
}