// See https://aka.ms/new-console-template for more information
/* Console.WriteLine("Hello, World!");
int a;
int b;
a=10;
b=a;
Console.WriteLine("valor de a:"+a);
Console.WriteLine("valor de b:"+b); */
// Ejercicio 01
/*Console.WriteLine("Ingrese un numero: ");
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
}*/
//Ejercicio 02
int operacion;
int bandera = 1;
do
{
    do
    {
        Console.WriteLine("¿Que operacion desea realizar?\n1. Sumar\n2. Restar\n3. Multiplicar\n4. Dividir\nSeleccione el numero de la opcion: ");
        if (!int.TryParse(Console.ReadLine(), out operacion)){
            operacion = -1;
            Console.WriteLine("Opcion no valida");
        }
    }while(operacion<0 || operacion>5);

    int a, b;

    do
    {
        Console.WriteLine("Ingrese el primer numero a operar: ");
    }while(!int.TryParse(Console.ReadLine(), out a));

    do
    {
        Console.WriteLine("Ingrese el segundo numero a operar: ");
    }while(!int.TryParse(Console.ReadLine(), out b));

    int resultado;

    switch (operacion)
    {
        case 1:
            resultado = a + b;
            break;
        case 2:
            resultado = a - b;
            break;
        case 3:
            resultado = a * b;
            break;
        case 4:
            resultado = a / b;
            break;
        default:
            resultado = -9999;
            break;
    }

    Console.WriteLine($"El resultado de la operacion es: {resultado}");
    Console.WriteLine("¿Desea realizar otra operacion? (0 = No, 1 = Si)");
    if(!int.TryParse(Console.ReadLine(), out bandera))
    {
        bandera = 0;
    }
}while(bandera == 1);
double numero;
do
{
    Console.WriteLine("Ingrese un numero valido: ");
}while(!double.TryParse(Console.ReadLine(), out numero));
Console.WriteLine($"El valor absoluto del numero: {Math.Abs(numero)}\nEl Cuadrado del numero: {Math.Pow(numero, 2)}\nLa raiz cuadrada del numero: {Math.Sqrt(numero)}\nEl seno del numero: {Math.Sin(numero)}\nEl coseno del numero: {Math.Cos(numero)}\nParte entera del numero: {(int)Math.Truncate(numero)}");

double num1, num2;

do
{
    Console.WriteLine("Ingrese un numero valido:");
}while(!double.TryParse(Console.ReadLine(), out num1));
do
{
    Console.WriteLine("Ingrese otro numero valido:");
}while(!double.TryParse(Console.ReadLine(), out num2));

Console.WriteLine($"El maximo entre los dos numeros: {Math.Max(num1, num2)}\nEl maximo entre los dos numeros: {Math.Min(num1, num2)}");