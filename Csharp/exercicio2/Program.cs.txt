
using System;
class HelloWorld {
  static void Main() {
      
    var inicial = 0;  
    var final = 0; 
      
    Console.WriteLine("Digite o número inicial: ");
         int.TryParse(Console.ReadLine(), out inicial);
         
    Console.WriteLine("Digite o número final: ");
         int.TryParse(Console.ReadLine(), out final);
         
    Console.WriteLine("------------------------------");     
         
    if(inicial < final)
    {
        for(int i = inicial; i < final; i++){
            Console.WriteLine(i);
        }
    }
    else
    { Console.WriteLine("O número inicial deve ser menor que o número final!");
  }
}
}