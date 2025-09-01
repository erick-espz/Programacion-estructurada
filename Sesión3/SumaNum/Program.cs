//Suma de numeros pares

Console.Write("Ingrese un numero limite: ");
int limite = Convert.ToInt32(Console.ReadLine());

int suma = 0;
int contador = 2;

while (contador <= limite)
{
    suma += contador;
    contador += 2;
}

Console.WriteLine($"La suma de los numeros pares hasta {limite} es: {suma}");
{
    suma += 0;
    contador += 2;

}
Console.WriteLine($"La suma de los numeros pares hasta {limite} es: {suma}");