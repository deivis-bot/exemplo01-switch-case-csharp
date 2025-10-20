using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exemplo_Dia_da_Semana
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1° Passo - Declarar as variaveis
            int diadasemana;


            //2° Passo - Entradas 
            Console.Write("Digite um número de 1 a 7:");
            diadasemana = int.Parse(Console.ReadLine());

            //3° Passo - Saída
            switch (diadasemana)
            {
                case 1:
                        Console.Write("Hoje é domingo");
                    break;

                    case 2:
                        Console.Write("Hoje é segunda-feira");
                    break;

                    case 3:
                        Console.Write("Hoje é terça-feira");
                    break;

                    case 4:
                        Console.Write("Hoje é quarta-feira");
                    break;

                    case 5:
                        Console.Write("Hoje é quinta-feira");
                    break;

                    case 6:
                        Console.Write("Hoje é sexta-feira");
                    break;

                    case 7:
                        Console.Write("Hoje é sabado");
                    break;

                    default:
                        Console.Write("Você deve digitar um número de 1 a 7!");
                    break;
                

            }
        }
    }
}
