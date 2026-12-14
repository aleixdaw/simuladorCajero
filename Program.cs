string pin = "1234";
double saldo = 1000.0;
int intentosMax = 3;
int intentos = 0;

Console.Write("Introduce el PIN: ");
    string pinIntroducido = (Console.ReadLine() ?? "");

if (pinIntroducido != pin)
{
    intentos++;
    int intentosRestantes = intentosMax - intentos;
    Console.WriteLine($"PIN incorrecto. Intentos restantes: {intentosRestantes}");
    if (intentos >= intentosMax)
    {
        Console.WriteLine("Tarjeta bloqueada. Contacte con su banco.");
        return;
    }
}
else
{
    Console.WriteLine("PIN correcto. Acceso concedido.");
}


int opcion;

do
{
    Console.WriteLine("\n=== CAJERO AUTOMÁTICO ===");
    Console.WriteLine("1. Consultar saldo");
    Console.WriteLine("2. Ingresar dinero");
    Console.WriteLine("3. Retirar dinero");
    Console.WriteLine("4. Simular ahorro mensual");
    Console.WriteLine("5. Salir");

    Console.Write("Elige una opción: ");
    opcion = int.Parse(Console.ReadLine() ?? "");

    switch (opcion)
    {
        case 1:
            Console.WriteLine("Tu saldo es:" + saldo);
            break;

        case 2:
            Console.WriteLine("Ingresar dinero");
            
            Console.WriteLine("Introduce la cantidad a ingresar: ");
            saldo += double.Parse(Console.ReadLine() ?? "");
            break;

        case 3:
            Console.WriteLine("Retirar dinero");
            
            Console.WriteLine("Introduce la cantidad a retirar: ");
            saldo -= double.Parse(Console.ReadLine() ?? "");
            break;

        case 4:
            Console.WriteLine("Simular ahorro mensual");
            
            Console.WriteLine("¿Cuántos meses quieres simular?");
            int meses = int.Parse(Console.ReadLine() ?? "");

            Console.WriteLine("¿Cuánto dinero aportarás cada mes?");
            double aportacion = double.Parse(Console.ReadLine() ?? "");

            double saldoSimulado = saldo;

            for (int i = 1; i <= meses; i++)
            {
                saldoSimulado += aportacion;
                Console.WriteLine("Mes " + i + ": " + saldoSimulado + " €");
            }
            break;

        case 5:
            Console.WriteLine("Gracias por utilizar nuestro cajero. ¡Hasta pronto!");
            break;

        default:
            Console.WriteLine("Opción no válida. Inténtalo de nuevo.");
            break;
    }

} while (opcion != 5);

