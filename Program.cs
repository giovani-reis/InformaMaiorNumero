using System.ComponentModel.DataAnnotations;

namespace TerceiroProj
{
    internal class Program
    {



        static void Main(string[] args)
        {

            int max = 0, min, indice = 0;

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

            int procuraMaior(List<int> lista1)
            {
                max = 0;
                for (int i = 0;i < lista1.Count;i++)
                {
                    if (lista1[i] >= max)
                    {
                        max = lista1[i];
                        indice = i;

                    }
                    


                }
                return indice;
            }// procuraMaior


            //INICIO DO PROGRMA
            Console.WriteLine("Programa que informa o maior número de uma lista\n");
           
            Console.Write("Digite a quantidade de números: ");
            int quantia = ValidaEntrada(); 
            List<int> list = new List<int>(quantia);

            for (int i = 0; i < quantia; i++)
            {
                while (true)
                {
                    try
                    {
                        i++;
                        Console.Write("Digite o " + i + "º número: ");
                        i--;
                        list.Add(int.Parse(Console.ReadLine()));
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



            //MAIOR NUMERO
            for (int i = 0;i < list.Count; i++)
            {
                if (list[i] > max)
                {
                    max = list[i];

                }

            }


            // MENOR NUMERO
            min = max;
            int maxFinal = max;
            for(int i = 0; i<list.Count; i++) { 
                if (list[i] < min)
                {
                    min = list[i];
                }
            }

            //ORDEM CRESCENTE
            List<int> ordenado = new List<int>();
            int tamanho = list.Count;

            //Oderna decreescente
            for (int i = 0;i < tamanho;i++)
            {
                indice = procuraMaior(list);
                ordenado.Add(list[indice]);
                list.RemoveAt(indice);

            }

            Console.Write("\nOrdem Crescente: ");
            for (int i = (ordenado.Count-1); i >= 0; i--)
            {
                if (i > 0)
                {
                    Console.Write(ordenado[i]+", ");

                }
                else
                {
                    Console.Write(ordenado[i]+".");

                }
            }

            Console.Write("\nOrdem Decrescente: ");
            foreach (int i in ordenado)
            {
                if (i != min)
                {
                    Console.Write(i + ", ");
                }
                else
                {
                    Console.Write(i + ".");
                }
            }

            Console.WriteLine("\n\nO maior é número: " + maxFinal
                +"\nO menor número é: "+min);



        }//main
    }//class
}//namespace