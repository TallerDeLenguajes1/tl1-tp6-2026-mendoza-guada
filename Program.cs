// See https://aka.ms/new-console-template for more information
using System.Timers;

//Console.WriteLine("Hello, World!");//

Console.WriteLine("INVERTIR LAS CIFRAS DE UN NUMERO");
int numero, invertido = 0;
Console.WriteLine("Ingrese un número: ");
numero = int.Parse(Console.ReadLine());
Console.WriteLine("El número ingresado es "+numero);

while (numero>0){
    int cifra = numero%10;
    invertido = invertido *10 + cifra ;
    numero = numero/10;
}

Console.WriteLine("El número que usted ingresó invertido es "+invertido);

