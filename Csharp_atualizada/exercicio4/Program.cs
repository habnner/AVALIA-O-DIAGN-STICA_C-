
using System;
class HelloWorld {
  static void Main() {
      
string[] alunos = new string[5];
double[] notas = new double[5];
int opcao = 0;
int contador = 0;

while(opcao != 4){
    
    Console.WriteLine("Escolha uma das opções:");
    Console.WriteLine("------------------------------------");
    Console.WriteLine("Cadastrar Aluno = 1");
    Console.WriteLine("Listar Aluno = 2");
    Console.WriteLine("Mostrar Média = 3");
    Console.WriteLine("Exit = 4");
    
    int.TryParse(Console.ReadLine(), out opcao);
    
    switch(opcao){
        
        case 1:
                if(contador < 5)
                {
                    Console.Write("Digite o nome do aluno: ");
                    alunos[contador] = Console.ReadLine();

                    Console.Write("Digite a nota: ");
                    double.TryParse(Console.ReadLine(), out notas[contador]);

                    contador++;
                }
                else
                {
                    Console.WriteLine("Limite de alunos atingido.");
                }
            break;

            case 2:
                Console.WriteLine("\nLista de alunos:");
                for(int i = 0; i < contador; i++)
                {
                    Console.WriteLine(alunos[i] + " - Nota: " + notas[i]);
                }
            break;

            case 3:
                double soma = 0;

                for(int i = 0; i < contador; i++)
                {
                    soma += notas[i];
                }

                if(contador > 0)
                {
                    double media = soma / contador;
                    Console.WriteLine("Média das notas: " + media);
                }
                else
                {
                    Console.WriteLine("Nenhum aluno cadastrado.");
                }
            break;

            case 4:
                Console.WriteLine("Programa encerrado.");
            break;

            default:
                Console.WriteLine("Opção inválida.");
            break;
        }
    }
  }
}