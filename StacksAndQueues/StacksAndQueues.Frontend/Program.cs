using StacksAndQueues.Backend;
var stack = new StackUsingAnArray<string>(5);
var option = string.Empty;

do
{
    option = Menu();
    switch (option)
    {
        case "1":
            Console.WriteLine("Digite el elemento a aplicar: ");
            var element = Console.ReadLine() ?? string.Empty;
            stack.Push(element);
            Console.WriteLine($"Elemento '{element}' apilado.");
            break;
        case "2":
            try 
            {
                var poppedElement = stack.Pop();
                Console.WriteLine($"Elemento '{poppedElement}' desapilado.");
            }
            catch(InvalidOperationException ex)
            {
            Console.WriteLine(ex.Message);
            }
            break; 
        case "3":
            try
            {
                var topElement = stack.Peek();
                Console.WriteLine($"El tope de la pila es: '{topElement}'");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            break;
        case "0":
            Console.WriteLine("Saliendo del programa.....");
            break;
        default:
            Console.WriteLine("Opcion no valida, porfavor, intente de nuevo.");
                break;
    }
} while (option.ToLower() != "0");

string Menu() 
{
    Console.WriteLine("1. Apilar ");
    Console.WriteLine("2. Desapilar ");
    Console.WriteLine("3. Ver tope ");
    Console.WriteLine("0. Salir ");
    Console.WriteLine("Digite su opcion: ");
    return Console.ReadLine() ?? string.Empty; 
}