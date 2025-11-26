using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace poyito
{
    class Program
    {
        public class Producto
        {
            public string codigo1 { get; set; }
            public string nombre1 { get; set; }
            public int cantidad1 { get; set; }
            public double precio1 { get; set; }
            public double total1 { get; set; }

            public Producto(string codigo2, string nombre2, int cantidad2, double precio2)
            {
                codigo1 = codigo2.ToUpper();
                nombre1 = nombre2;
                cantidad1 = cantidad2;
                precio1 = precio2;
                total1 = cantidad2 * precio2;
            }
        }
        static public void Insertar(Producto[] arreglo, ref int contador)
        {
            for (int i = contador; i < arreglo.Length; i++)
            {
                Console.WriteLine("PRODUCTO " + (i + 1) + ": ");
                Console.Write("Nombre: "); string nombre = Console.ReadLine();
                Console.Write("Código: "); string codigo = Console.ReadLine();
                int cantidad;
                while (true)
                {
                    Console.Write("Cantidad: ");
                    if ((int.TryParse(Console.ReadLine(), out cantidad)) && cantidad > 0)
                        break;
                    Console.WriteLine("ERROR, la cantidad ingresada no es válida, intenta nuevamente...");
                }
                double precio;
                while (true)
                {
                    Console.Write("Precio: ");
                    if ((double.TryParse(Console.ReadLine(), out precio)) && precio > 0)
                        break;
                    Console.WriteLine("ERROR, el precio ingresado no es válido, intenta nuevamente...");
                }
                arreglo[i] = new Producto(codigo, nombre, cantidad, precio);
                Console.WriteLine("Producto registrado con éxito!");
                contador++;
                if (i < arreglo.Length - 1)
                {
                    char sigue;
                    while (true)
                    {
                        Console.Write("Deseas ingresar otro producto? (S/N): ");
                        sigue = Console.ReadKey().KeyChar; Console.WriteLine();
                        sigue = char.ToLower(sigue);
                        if (sigue == 's' || sigue == 'n')
                            break;
                        else
                        {
                            Console.WriteLine("ERROR, la opción ingresada no es válida, intenta nuevamente...");
                        }
                    }
                    if (sigue == 'n') break;
                }
                else
                {
                    Console.Write("Limite de productos alcanzado, el programa volverá al menú principal en breve...");
                    Thread.Sleep(3000);
                }
            }
        }
        static void Mostrar(Producto[] arreglo, int contador)
        {
            if (contador == 0)
            {
                Console.WriteLine("Aún no has ingresado productos");
                Console.WriteLine("Volviendo al menú principal...");
                Thread.Sleep(3000);
            }
            else
            {
                Console.WriteLine("\n--- LISTA DE PRODUCTOS ---");
                Console.WriteLine("{0,-12} {1,-18} {2,-12} {3,12} {4,15} {5, 15}", "Producto", "Nombre", "Código", "Cantidad", "Precio", "Total");
                Console.WriteLine(new string('-', 89));
                for (int i = 0; i < contador; i++)
                {
                    Console.WriteLine("{0,-12} {1,-18} {2,-12} {3,12} {4,15:C2} {5,15:C2}",
                        i + 1,
                        arreglo[i].nombre1,
                        arreglo[i].codigo1,
                        arreglo[i].cantidad1,
                        arreglo[i].precio1,
                        arreglo[i].total1
                        );
                }
                Console.ReadKey();
            }
        }
        static void Modificar(Producto[] arreglo, ref int contador)
        {
            if (contador == 0)
            {
                Console.WriteLine("Aún no has ingresado productos");
                Console.WriteLine("Volviendo al menú principal...");
                Thread.Sleep(3000);
            }
            else
            {
                string codibusca;
                Console.Write("Escribe el código del producto que deseas modificar: "); codibusca = Console.ReadLine();
                bool encontrado = false;
                for (int i = 0; i < contador; i++)
                {
                    if (codibusca == arreglo[i].codigo1)
                    {
                        encontrado = true;
                        Console.WriteLine("DATOS ACTUALES DEL PRODUCTO: ");
                        Console.WriteLine("Nombre: " + arreglo[i].nombre1);
                        Console.WriteLine("Código: " + arreglo[i].codigo1);
                        Console.WriteLine("Cantidad: " + arreglo[i].cantidad1);
                        Console.WriteLine("Precio: " + arreglo[i].precio1);
                        while (true)
                        {
                            Console.WriteLine("Qué dato deseas cambiar? (N: Nombre, C: Código, X: Cantidad, P: Precio)");
                            char datocambia = char.ToLower(Console.ReadKey().KeyChar);
                            Console.WriteLine();
                            switch (datocambia)
                            {
                                case 'n':
                                    string nombretempo;
                                    Console.Write("Ingresa el nuevo nombre del producto: "); nombretempo = Console.ReadLine();
                                    arreglo[i].nombre1 = nombretempo;
                                    Console.WriteLine("Dato actualizado con éxito!");
                                    break;
                                case 'c':
                                    string coditempo;
                                    Console.Write("Ingresa el nuevo código del producto: "); coditempo = Console.ReadLine();
                                    arreglo[i].codigo1 = coditempo;
                                    Console.WriteLine("Dato actualizado con éxito!");
                                    break;
                                case 'x':
                                    int cantitempo;
                                    while (true)
                                    {
                                        Console.Write("Ingresa la nueva cantidad del producto: ");
                                        if ((int.TryParse(Console.ReadLine(), out cantitempo)) && cantitempo > 0)
                                            break;
                                        Console.WriteLine("ERROR, la cantidad ingresada no es válida, intenta nuevamente...");
                                    }
                                    arreglo[i].cantidad1 = cantitempo;
                                    arreglo[i].total1 = arreglo[i].cantidad1 * arreglo[i].precio1;
                                    Console.WriteLine("Dato actualizado con éxito!");
                                    break;
                                case 'p':
                                    double preciotempo;
                                    while (true)
                                    {
                                        Console.Write("Ingresa el nuevo precio del producto: ");
                                        if ((double.TryParse(Console.ReadLine(), out preciotempo)) && preciotempo > 0)
                                            break;
                                        Console.WriteLine("ERROR, el precio ingresado no es válido, intenta nuevamente...");
                                    }
                                    arreglo[i].precio1 = preciotempo;
                                    arreglo[i].total1 = arreglo[i].cantidad1 * arreglo[i].precio1;
                                    Console.WriteLine("Dato actualizado con éxito!");
                                    break;
                                default:
                                    Console.WriteLine("ERROR, la opción ingresada no es válida, intenta nuevamente...");
                                    continue;
                            }
                            char seguir;
                            while (true)
                            {
                                Console.Write("Deseas modificar otro dato? (S/N): ");
                                seguir = char.ToLower(Console.ReadKey().KeyChar);
                                Console.WriteLine();
                                if (seguir == 's' || seguir == 'n')
                                    break;
                                else
                                {
                                    Console.WriteLine("ERROR, la opción ingresada no es válida, intenta nuevamente...");
                                }
                            }
                            if (seguir == 'n') break;
                        }
                    }
                }
                if (encontrado == false)
                {
                    Console.WriteLine("El código ingresado no pertenece a ningún producto registrado :(");
                    Console.WriteLine("Volviendo al menú principal...");
                    Thread.Sleep(3000);
                }
            }
        }
        static public void Buscar(Producto[] arreglo, string codibusca, ref int contador)
        {
            if (contador == 0)
            {
                Console.WriteLine("Aún no has ingresado productos");
                Console.WriteLine("Volviendo al menú principal...");
                Thread.Sleep(3000);
            }
            else
            {
                bool encontrado = false;
                for (int i = 0; i < contador; i++)
                {
                    if (arreglo[i].codigo1.ToLower().Contains(codibusca))
                    {
                        Console.WriteLine("El producto que buscas es: " + arreglo[i].nombre1);
                        encontrado = true;
                        break;
                    }
                }
                if (encontrado == false) Console.WriteLine("El producto que buscas no existe, ingresa su código correctamente...");
                Thread.Sleep(3000);
            }
        }
        static public void Ordenar(Producto[] arreglo, int contador)
        {
            if (contador == 0)
            {
                Console.WriteLine("Aún no has ingresado productos");
                Console.WriteLine("Volviendo al menú principal...");
                Thread.Sleep(3000);
            }
            else
            {
                for (int i = 0; i < contador - 1; i++)
                {
                    for (int j = 0; j < contador - 1 - i; j++)
                    {
                        if (arreglo[j].nombre1.CompareTo(arreglo[j + 1].nombre1) > 0)
                        {
                            Producto temp = arreglo[j];
                            arreglo[j] = arreglo[j + 1];
                            arreglo[j + 1] = temp;
                        }
                    }
                }
                Console.WriteLine("Productos ordenados alfabéticamente :)");
                Thread.Sleep(3000);
            }
        }
        static void Seleccionar(Producto[] arreglo, ref int contador, string codibusca)
        {
            if (contador == 0)
            {
                Console.WriteLine("Aún no has ingresado productos");
                Console.WriteLine("Volviendo al menú principal...");
                Thread.Sleep(3000);
            }
            else
            {
                bool encontrado = false;
                for (int i = 0; i < contador; i++)
                {
                    if (codibusca == arreglo[i].codigo1)
                    {
                        Console.WriteLine("El producto ha sido encontrado! Estos son sus datos: ");
                        Console.WriteLine("Nombre: " + arreglo[i].nombre1);
                        Console.WriteLine("Cantidad: " + arreglo[i].cantidad1);
                        Console.WriteLine("Precio unitario: " + arreglo[i].precio1);
                        Console.WriteLine("Total: " + arreglo[i].total1);
                        encontrado = true;
                        break;
                    }
                }
                if (encontrado == false) Console.WriteLine("El producto no ha sido encontrado, ingresa su código correctamente...");
                Thread.Sleep(3000);
            }
        }
        public static void Eliminar(Producto[] arreglo, string eliminado, ref int contador)
        {
            if (contador == 0)
            {
                Console.WriteLine("Aún no has ingresado productos");
                Console.WriteLine("Volviendo al menú principal...");
                Thread.Sleep(3000);
            }
            else
            {
                bool encontrado = false;
                for (int i = 0; i < contador; i++)
                {
                    if (eliminado == arreglo[i].codigo1)
                    {
                        for (int j = i; j < contador - 1; j++)
                        {
                            arreglo[j] = arreglo[j + 1];
                        }
                        arreglo[contador - 1] = null;
                        contador--;
                        encontrado = true;
                        break;
                    }
                }
                if (encontrado == true)
                {
                    Console.WriteLine("Producto eliminado con éxito! El arreglo actualizado se mostrará en breve...");
                    Thread.Sleep(3000);
                    Mostrar(arreglo, contador);
                    Console.ReadKey();
                }
                else
                {
                    Console.WriteLine("El producto que buscas no ha sido encontrado :(");
                    Console.WriteLine("Volviendo al menú principal...");
                    Thread.Sleep(3000);
                }
            }
        }
        static void Main(string[] args)
        {
            Producto[] productos = new Producto[5];
            int contador = 0;
            int opcion;
            do
            {
                Console.WriteLine("\n--- MENÚ PRINCIPAL ---");
                Console.WriteLine("1. Insertar");
                Console.WriteLine("2. Mostrar");
                Console.WriteLine("3. Modificar");
                Console.WriteLine("4. Buscar");
                Console.WriteLine("5. Ordenar");
                Console.WriteLine("6. Seleccionar");
                Console.WriteLine("7. Salir");
                while (true)
                {
                    Console.Write("Elige una opción: ");
                    string entrada = Console.ReadLine();
                    if (int.TryParse(entrada, out opcion))
                        break;
                    Console.WriteLine("ERROR: Debes ingresar un número...");
                }
                switch (opcion)
                {
                    case 1:
                        Insertar(productos, ref contador);
                        break;
                    case 2:
                        Mostrar(productos, contador);
                        break;
                    case 3:
                        Modificar(productos, ref contador);
                        break;
                    case 4:
                        string codigon;
                        Console.Write("Ingresa el código del producto a buscar: "); codigon = Console.ReadLine();
                        Buscar(productos, codigon, ref contador);
                        break;
                    case 5:
                        Ordenar(productos, contador);
                        break;
                    case 6:
                        string buscado;
                        Console.Write("Ingresa el código del producto a buscar: "); buscado = Console.ReadLine();
                        Seleccionar(productos, ref contador, buscado);
                        break;
                    case 7:
                        Console.WriteLine("Saliendo del programa...");
                        Thread.Sleep(3000);
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }
            } while (opcion != 7);
        }
    }
}

