//using ProyectoJeringozo;


//public class Program
//{
//    public static void Main()
//    {
//        Jeringozo jeringozo = new Jeringozo();
//        string opcion = "0";

//        while (opcion != "3")
//        {

//            Console.WriteLine("------------MENU-------------");
//            Console.WriteLine("    Ingrese la opcion que decea realizar");
//            Console.WriteLine("");
//            Console.WriteLine("1- Encriptar texto a Jeringozo");
//            Console.WriteLine("2- Desencriptar texto Jeringoso");
//            Console.WriteLine("3- Salir");

//            opcion = Console.ReadLine();

//            if (opcion == "1")
//            {
//                Console.Clear();
//                Console.WriteLine("Ingrese un texto para pasarlo a Jeringozo");
//                string texto = Console.ReadLine();

//                string encriptado = jeringozo.Encriptar(texto);
//                Console.WriteLine("Texto encriptado: " + encriptado);
//            }
//            if (opcion == "2")
//            {
//                Console.Clear();
//                Console.WriteLine("Ingrese el texto Jeringozo para pasarlo a normal");
//                string textoJeringozo = Console.ReadLine();
//                string desencriptado = jeringozo.Desencriptar(textoJeringozo);
//                Console.WriteLine("El texto jeringozo a nomral seria : " + desencriptado);
//            }
//        }
//    }
//}