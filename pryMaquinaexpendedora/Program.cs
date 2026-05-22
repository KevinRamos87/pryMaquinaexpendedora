using System.Runtime.Intrinsics.X86;
using System.Xml.Linq;
using static System.Formats.Asn1.AsnWriter;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace pryMaquinaexpendedora
{
    internal class Program
    {
        //Tipo de datos: Elegi float para el uso del dinero porque puede que exista productos que tengan precio con decimal
        //  el int en el inventario pk no se pueden comprar productos a medias

        //Utilicé atributos privados para proteger los datos del producto, especialmente el inventario.
        //El inventario no puede modificarse directamente desde el main solo mediante los métodos como hacerCompra y Abastecer 
        //    donde se revisa que los datos sean correctos
        static void Main(string[] args)
        {
            producto coca = new producto("Coca Cola", 10, 20);
            producto chetos = new producto("Chetos", 5, 18);
            producto galletas = new producto("Galletas", 7, 15);
            producto agua = new producto("Agua", 20, 12);

            int opcion = 0;

            while (opcion != 4)
            {
                Console.Clear();

                Console.WriteLine("=======================================");
                Console.WriteLine("     MAQUINA EXPENDEDORA UTHH");
                Console.WriteLine("=======================================");

                // MENU
                Console.WriteLine("Lista de opciones");
                Console.WriteLine("1. Ver productos");
                Console.WriteLine("2. Comprar");
                Console.WriteLine("3. Rellenar");
                Console.WriteLine("4. Salir");

                Console.Write("\nSelecciona una opcion: ");

                opcion = int.Parse(Console.ReadLine());

                Console.Clear();

                switch (opcion)
                {
                    // MOSTRAR PRODUCTOS
                    case 1:

                        Console.WriteLine("=====PRODUCTOS DISPONIBLES=====");
                        Console.WriteLine("");

                        Console.WriteLine(coca.mostrarproducto());
                        Console.WriteLine(chetos.mostrarproducto());
                        Console.WriteLine(galletas.mostrarproducto());
                        Console.WriteLine(agua.mostrarproducto());

                        Console.ReadKey();
                    break;

                    // COMPRAR
                    case 2:

                        Console.WriteLine("=====COMPRAR PRODUCTO=====");
                        Console.WriteLine("");

                        Console.WriteLine("1. Coca Cola");
                        Console.WriteLine("2. Chetos");
                        Console.WriteLine("3. Galletas");
                        Console.WriteLine("4. Agua");
                        
                        Console.Write("\n Selecciona producto: ");
                        int opciondecompra = int.Parse(Console.ReadLine());

                        Console.Write("Cantidad a comprar: ");
                        int cantidad = int.Parse(Console.ReadLine());

                        Console.WriteLine("");

                        if (opciondecompra == 1)
                        {
                            Console.WriteLine(coca.hacerCompra(cantidad));
                        }
                        else if (opciondecompra == 2)
                        {
                            Console.WriteLine(chetos.hacerCompra(cantidad));
                        }
                        else if (opciondecompra == 3)
                        {
                            Console.WriteLine(galletas.hacerCompra(cantidad));
                        }
                        else if (opciondecompra == 4)
                        {
                            Console.WriteLine(agua.hacerCompra(cantidad));
                        }
                        else
                        {
                            Console.WriteLine("Producto inexistente");
                        }

                        Console.ReadKey();
                    break;

                    // rellenar
                    case 3:

                        Console.WriteLine("=====RELLENAR PRODUCTOS=====");                        
                        Console.WriteLine("\n 1. Coca Cola");
                        Console.WriteLine("2. Chetos");
                        Console.WriteLine("3. Galletas");
                        Console.WriteLine("4. Agua");

                        Console.Write("\nSelecciona producto: ");

                        int producto = int.Parse(Console.ReadLine());

                        Console.Write("Cantidad a agregar: ");
                        int agregar = int.Parse(Console.ReadLine());

                        Console.WriteLine("");

                        if (producto == 1)
                        {
                            Console.WriteLine(coca.Abastecer(agregar));
                        }
                        else if (producto == 2)
                        {
                            Console.WriteLine(chetos.Abastecer(agregar));
                        }
                        else if (producto == 3)
                        {
                            Console.WriteLine(galletas.Abastecer(agregar));
                        }
                        else if (producto == 4)
                        {
                            Console.WriteLine(agua.Abastecer(agregar));
                        }
                        else
                        {
                            Console.WriteLine("Producto invalido");
                        }

                        Console.ReadKey();
                    break;

                        
                    //salir
                    case 4:

                        Console.WriteLine("Que tenga buen dia...");
                    break;

                    // Opcion invalida
                    default:

                        Console.WriteLine("Opcion invalida");

                        Console.ReadKey();
                    break;
                }
            }
        }
    }
}
