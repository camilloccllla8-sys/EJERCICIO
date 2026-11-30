using System;
class Program

{

    // Requerimiento 1: validar que no venga 0 o negativo
    static bool ValidarDatos(double precio, double cantidad)
    {
        if (precio > 0 && cantidad > 0)
        {
            return true;
        }
        else
        {
            Console.WriteLine("ALERTA: precio y cantidad deben ser mayores a 0");
            return false;
        }
    }
    static void Main()
    {
        string[] codigos = { "OC-101", "OC-102", "OC-103", "OC-104", "OC-105", "OC-106" };
        string[] proveedores = { "TechCorp", "LogiExpress", "InsumosGlobal", "TechCorp", "AlfaSuministros", "ServiRedes" };

        double[,] datos = {

      { 150, 10 },
      { 450, 2 },
      { 80, 50 },
      { 1200, 1 },
      { 25, 100 },
      { 600, 3 }
    };

        // Requerimiento 2: acumulador y contador

        double granTotal = 0;
        int contador = 0;

        for (int i = 0; i < 6; i++)
        {
            double precio = datos[i, 0];
            double cantidad = datos[i, 1];
            if (ValidarDatos(precio, cantidad) == true)

            {
                double monto = precio * cantidad;
                granTotal = granTotal + monto;

                if (monto > 1000)
                {
                    contador = contador + 1;
                }
                Console.WriteLine(codigos[i] + " - " + proveedores[i] + " - Monto: " + monto);
            }
        }


        Console.WriteLine("--------------------");
        Console.WriteLine("Gran Total: " + granTotal);
        Console.WriteLine("Compras criticas: " + contador);
        Console.ReadKey();

    }

}