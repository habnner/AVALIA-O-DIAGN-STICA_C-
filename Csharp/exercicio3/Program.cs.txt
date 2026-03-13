
using System;
class HelloWorld {
  static void Main() {
      
   int[] numeros = new int[10];
   
   for(int i = 0; i < 10; i++ ){
       
       Console.WriteLine("Digite um número: ");
       int.TryParse(Console.ReadLine(), out numeros[i]);
   }
   
   int maior = numeros[0];
   
   for(int i = 1; i < 10; i++){
       
       if(numeros[i] > maior){
           maior = numeros[i];
       }
   }
    Console.WriteLine("O numero maior digitado é: " + maior);
   
}
}