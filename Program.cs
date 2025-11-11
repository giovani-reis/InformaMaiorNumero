using System.ComponentModel.DataAnnotations;

namespace TerceiroProj
{
    internal class Program
    {



        static void Main(string[] args)
        {
            int ValidaEntrada()
            {
                int quantia;
                while (true)
                {
                    try
                    {
                    
                        quantia = int.Parse(Console.ReadLine());
                    
                        if (quantia < 1)
                        {
                            Console.WriteLine("Apenas números positivos!");
                            continue;
                        }
                        break;
                    }
                    catch
                    {
                        Console.Clear();
                        Console.WriteLine("ERRO. Digite apenas númweos!");
                    }

                }//while true   
                return quantia;
            }//VALIDA ENTRADA



            //INICIO DO PROGRMA
            Console.WriteLine("Programa que informa o maior número de uma lista\n");
           
            Console.Write("Digite a quantidade de números: ");
            int quantia = ValidaEntrada();
            int[] list = new int[quantia];
            for (int i = 0; i < list.Length; i++)
            {
                while (true)
                {
                    try
                    {
                        i++;
                        Console.Write("Digite o "+i+"º número: ");
                        i--;
                        list[i] = int.Parse(Console.ReadLine());
                        if (list[i] < 0)
                        {
                            Console.WriteLine("Apenas números positivos!");
                            continue;
                        }
                        break;
                    }
                    catch
                    {
                        Console.Clear();
                        Console.WriteLine("ERRO. Digite apenas númweos!");
                    }

                }//while true

            }//for

            int max = 0;
            for (int i = 0;i < list.Length; i++)
            {
                if (list[i] > max)
                {
                    max = list[i];

                }
            }

            Console.WriteLine("O maior número da lista é " + max);



        }//main
    }//class
}//namespace