using PetShopCatalog.Entities;
using PetShopCatalog.Service;

namespace PetShopCatalog
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<IAnimal> animals = new List<IAnimal>();
            Connection c = new Connection();

            while (true)
            {
                Console.Clear();
                Console.WriteLine(c);

                // O try fica dentro do loop: uma entrada inválida mostra o erro
                // e volta ao menu, em vez de encerrar o programa.
                try
                {
                    int option = int.Parse(Console.ReadLine() ?? "");
                    switch (option)
                    {
                        case 1:
                            Console.Clear();
                            c.ListPrint(animals);
                            Console.ReadLine();
                            break;

                        case 2:
                            Console.Clear();
                            c.AddAnimal(animals);
                            break;

                        case 3:
                            Console.Clear();
                            c.RemoveAnimalByIndex(animals);
                            break;

                        case 9:
                            return;

                        default:
                            Console.WriteLine("Invalid option.");
                            Console.ReadLine();
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input: please enter a number.");
                    Console.ReadLine();
                }
                catch (Exception m) when (m is IOException or ArgumentException)
                {
                    Console.WriteLine(m.Message);
                    Console.ReadLine();
                }
            }
        }
    }
}
