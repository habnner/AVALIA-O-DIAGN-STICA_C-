
using System;
class HelloWorld {
  static void Main() {
      
        var opcao = 0;
        var resultado = 0;
        var num1 = 0;
        var num2 = 0;

      do{
      
    Console.WriteLine("escolha uma das opções:");
        Console.WriteLine("escolha uma das opções: A + B = 1");
        Console.WriteLine("escolha uma das opções: A - B = 2");
        Console.WriteLine("escolha uma das opções: A * B = 3");
        Console.WriteLine("escolha uma das opções: A / B = 4");
        Console.WriteLine("escolha uma das opções: Exit = 5");
        
        int.TryParse(Console.ReadLine(), out opcao);
        
    

    switch(opcao){
        
        case 1:
        
    Console.WriteLine("Digite o primeiro numero: ");
    int.TryParse(Console.ReadLine(), out num1);
    Console.WriteLine("Digite o segundo numero: ");
    int.TryParse(Console.ReadLine(), out num2);
    
    resultado = num1 + num2;
    
    Console.WriteLine($"Resultado de {num1} + {num2} : {resultado}");
    break;
    
        case 2:
        
    Console.WriteLine("Digite o primeiro numero: ");
    int.TryParse(Console.ReadLine(), out num1);
    Console.WriteLine("Digite o segundo numero: ");
    int.TryParse(Console.ReadLine(), out num2);
    
    resultado = num1 - num2;
    
    Console.WriteLine($"Resultado de {num1} - {num2} : {resultado}");
    break;
    
        case 3:
        
    Console.WriteLine("Digite o primeiro numero: ");
    int.TryParse(Console.ReadLine(), out num1);
    Console.WriteLine("Digite o segundo numero: ");
    int.TryParse(Console.ReadLine(), out num2);
    
    resultado = num1 * num2;
    
    Console.WriteLine($"Resultado de {num1} * {num2} : {resultado}");
    break;
    
        case 4:
        
    Console.WriteLine("Digite o primeiro numero: ");
    int.TryParse(Console.ReadLine(), out num1);
    Console.WriteLine("Digite o segundo numero: ");
    int.TryParse(Console.ReadLine(), out num2);
    
    if(num2 !=0){
    resultado = num1 / num2;
    
    Console.WriteLine($"Resultado de {num1} / {num2} : {resultado}");
    }
    else{
        Console.WriteLine("Divisão não possivel");
    }
    break;
    
    case 5:
    
    Console.WriteLine("Fim do programa!");
    break;
    
    default:
        Console.WriteLine("Invalido");
    break;
    
    }     
        
  } while (opcao !=5);
      
  }
}