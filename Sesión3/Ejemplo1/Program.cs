
string entrada = string.Empty;
bool entradaValida = false;

while (!entradaValida)
 {
    Console.Write("Ingrese un numero positivo : ");
    entrada = Console.ReadLine();

    if (int.TryParse(entrada, out int numero) && numero > 0)
    {
        entradaValida = true;
    }
    else
    {
        Console.WriteLine("Entrada no válida. Inténtalo de nuevo.");
    }
}
Console.WriteLine($"El número ingresado es: {entrada} (Positivo)");