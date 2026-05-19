// See https://aka.ms/new-console-template for more information
/* Console.WriteLine("Hello, World!");
int a;
int b;
a=10;
b=a;
Console.WriteLine("valor de a:"+a);
Console.WriteLine("valor de b:"+b); */
// Ejercicio 01
Console.WriteLine("Ingrese un numero: ");
int num;
if(int.TryParse(Console.ReadLine(), out num))
{
    int numInverso = 0;
    if(num > 0)
    {
        while (num > 0)
        {
            numInverso *= 10;
            numInverso += num % 10;
            num /= 10;
        }
    }
    if(numInverso != 0)
    {
       Console.WriteLine($"El numero invertido es: {numInverso}"); 
    } else
    {
        Console.WriteLine("El numero ingresado no es mayor que 0");
    }
    
} else
{
    Console.WriteLine("El numero no es valido");
}