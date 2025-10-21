using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace switchcase2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1° passo - vaiaveis

            string cor;

            //2°passo - entrada

            Console.Write("Digite uma cor em inglês:");
            cor = Console.ReadLine().ToUpper();

            // 3° paso - saida

            switch(cor)
            {
                case "GREEN":
                    Console.Write("A cor digitada em ptbr é VERDE!");
                    break;

                case "BLUE":
                    Console.Write("A cor digitada em pt-br é AZUL!");
                    break;

                case "RED":
                    Console.Write("A cor digitada em pt-br é VERMELHO!");
                    break ;

                case "YELLOW":
                    Console.Write("A cor digitada em pt-br é AMARELO!");
                    break;

                    default:
                    Console.Write("Essa não é correspondente");
                    break;  

            }


        }
    }
}
