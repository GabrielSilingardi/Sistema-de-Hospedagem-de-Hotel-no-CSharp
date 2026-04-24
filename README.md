# Sistema de Hospedagem de Hotel
Este projeto foi desenvolvido como parte do desafio da Formação .NET Developer, com o objetivo de explorar os conceitos fundamentais da linguagem C# e aplicar boas práticas de programação.

## Contexto Original
O desafio consistia em implementar um sistema de hospedagem para um hotel, utilizando as classes Pessoa, Suite e Reserva. O sistema deveria permitir o cadastro de hóspedes, a seleção de suítes disponíveis e o cálculo do valor da diária, incluindo um desconto de 10% para reservas com duração igual ou superior a 10 dias.

### Regras e Validações Originais
1. Capacidade da Suíte: Não deve ser possível reservar uma suíte com capacidade menor do que o número de hóspedes.
2. Quantidade de Hóspedes: O método ObterQuantidadeHospedes da classe Reserva deve retornar o número total de hóspedes cadastrados.
3. Cálculo do Valor da Diária: O método CalcularValorDiaria deve calcular o valor total da hospedagem com base no número de dias reservados e no valor da diária da suíte. Um desconto de 10% deve ser aplicado para reservas de 10 dias ou mais.

## Melhorias e Alterações Realizadas
Além de implementar as funcionalidades solicitadas no desafio, foram realizadas as seguintes melhorias no código:

1. Validações e Tratamento de Erros

- Adicionados tratamentos de exceções para entradas inválidas, como números fora do intervalo permitido ou valores não numéricos.
- Mensagens de erro mais claras foram implementadas para melhorar a experiência do usuário.

2. Refatoração do Código

- O método FiltrarCapacidadeDaSuite foi criado para centralizar a lógica de filtragem de suítes com base na capacidade, melhorando a legibilidade e reutilização do código.
- A classe Suite foi ajustada para incluir um método que retorna as suítes disponíveis como um dicionário, facilitando a leitura e manipulação dos dados.

3. Interface do Usuário

- Agora o usuário pode inserir as entradas de dados, como por exemplo... inserir a quantidade de hóspedes e escolhendo o local de hospedagem. 
- Adicionadas mensagens mais detalhadas no console para guiar o usuário durante o processo de reserva.
- Exibição das suítes disponíveis com informações formatadas, incluindo capacidade e valor da diária.

4. Estrutura do Projeto

- Organização do código em métodos menores e mais coesos, seguindo o princípio da responsabilidade única.
- Melhor uso de propriedades automáticas para encapsular os dados das classes.

5. Testes e Validação

- Testes manuais foram realizados para garantir que o sistema funciona corretamente em diferentes cenários, como:
  - Reservas com número máximo e mínimo de hóspedes.
  - Reservas com duração inferior e superior a 10 dias.
  - Seleção de suítes com capacidade insuficiente.

## Como Executar o Projeto
Certifique-se de ter o .NET 6.0 SDK instalado em sua máquina.
Clone este repositório:
```
git clone https://github.com/GabrielSilingardi/Sistema-de-Hospedagem-de-Hotel-no-CSharp.git
```

Navegue até o diretório do projeto:
```
cd Sistema-de-Hospedagem-de-Hotel-no-CSharp
```

Execute o projeto:
```
dotnet run
```

## Funcionalidades do Sistema

1. Cadastro de Hóspedes:

- O sistema solicita o número de hóspedes e valida se está dentro do intervalo permitido (1 a 5).
- Cada hóspede é identificado automaticamente como "Hóspede 1", "Hóspede 2", etc.

2. Seleção de Suítes:

- Exibe as suítes disponíveis com base na capacidade e permite ao usuário selecionar uma opção válida.

3. Cálculo do Valor da Diária:

- Calcula o valor total da hospedagem com base no número de dias e no valor da diária da suíte.
- Aplica um desconto de 10% para reservas de 10 dias ou mais.

4. Confirmação dos Dados:

- Exibe um resumo da reserva, incluindo o número de hóspedes, a suíte selecionada, o número de dias e o valor total.

## Estrutura do Código
- Pessoa: Representa os hóspedes, com propriedades para nome e sobrenome.
- Suite: Representa as suítes disponíveis, com informações sobre capacidade e valor da diária.
- Reserva: Gerencia o processo de reserva, incluindo o cadastro de hóspedes, a seleção de suítes e o cálculo do valor da diária.

## Conclusão
Com as melhorias implementadas, o sistema de hospedagem está mais robusto, intuitivo e alinhado com boas práticas de programação. Ele atende aos requisitos do desafio e oferece uma experiência de usuário aprimorada.