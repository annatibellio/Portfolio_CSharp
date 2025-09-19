using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nomeFuncionario, cargoFuncionario, nomeMes;
            int mes, metaHoras,horasPorDia, diasTrabalhados, totalHoras;
            //SISTEMA DE VERIFICAÇÃO DE META DE HORAS
            Console.WriteLine("*** VERIFICAÇÃO DE META DE HORAS POR MÊS ***\n");
            Console.WriteLine("Digite o nome do funcionário");
            nomeFuncionario = Console.ReadLine();

            Console.WriteLine("Digite o cargo do Funcionário");
            cargoFuncionario = Console.ReadLine();

            Console.WriteLine("Digite o número do mês");
            Console.WriteLine("1- Janeiro\n2- Fevereiro\n12- Dezembro");
            mes = int.Parse(Console.ReadLine());

            switch (mes)
            {
                case 1: //Janeiro
                    metaHoras = 168;
                    nomeMes = "Janeiro";
                    break;
                case 2:
                    metaHoras = 160;
                    nomeMes = "Fevereiro";
                    break;
                case 3:
                    metaHoras = 176;
                    nomeMes = "Março";
                    break;
                case 4:
                    metaHoras = 168;
                    nomeMes = "Abril";
                    break;
                case 5:
                    metaHoras = 176;
                    nomeMes = "Maio";
                    break;
                case 6:
                    metaHoras = 168;
                    nomeMes = "Junho";
                    break;
                case 7:
                    metaHoras = 176;
                    nomeMes = "Julho";
                    break;
                case 8:
                    metaHoras = 176;
                    nomeMes = "Agosto";
                    break;
                case 9:
                    metaHoras = 168;
                    nomeMes = "Setembro";
                    break;
                case 10:
                    metaHoras = 176;
                    nomeMes = "Outubro";
                    break;
                case 11:
                    metaHoras = 168;
                    nomeMes = "Novembro";
                    break;
                case 12:
                    metaHoras = 160;
                    nomeMes = "Dezembro";
                    break;
                default:
                    Console.WriteLine("Mês inválido");
                    return;
            }

            Console.WriteLine("Quantas horas o funcionário trabalhou por dia?");
            horasPorDia = int.Parse(Console.ReadLine());

            if (horasPorDia > 20 || horasPorDia < 1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Quantidade de horas não aceita");
                Console.WriteLine("Pressione Enter para reiniciar");
                Console.ReadLine();
                Console.ResetColor();
            }

            Console.WriteLine("Quantos dias no mês o(a) " +nomeFuncionario+" trabalhou?");
            diasTrabalhados = int.Parse(Console.ReadLine());

            if (diasTrabalhados < 1 || diasTrabalhados > 31)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Quantidade de dias não aceita");
                Console.WriteLine("Pressione Enter para reiniciar");
                Console.ReadLine();
                Console.ResetColor();
            }

            //Relatório com as informações

            Console.OutputEncoding = Encoding.UTF8; //para aceitar os emojis

            Console.ForegroundColor = ConsoleColor.Magenta;
            //Console.BackgroundColor = ConsoleColor.White; (isso serve para colocar fundo)
            Console.WriteLine("\n***📈 RELÁTORIO DO FUNCIONÁRIO 📉***");
            Console.ForegroundColor= ConsoleColor.Yellow; //como colocar cor 
            Console.WriteLine("Nome: "+nomeFuncionario);
            Console.WriteLine("Cargo: "+cargoFuncionario);
            Console.WriteLine("Mês analisado: " + nomeMes);
            totalHoras = diasTrabalhados * horasPorDia;
            Console.WriteLine("Total de horas trabalhadas: "+totalHoras);
            Console.WriteLine("Meta de horas para o mês: "+metaHoras);
            Console.ResetColor(); //reseta a cor

            if (totalHoras > metaHoras)
            {
                Console.ForegroundColor= ConsoleColor.Green;
                Console.WriteLine("Meta atingida e ultrapassada!\nExcelente desempenho!");
                Console.WriteLine("Horas acima da meta: " + (totalHoras - metaHoras) + "h.");
                Console.ResetColor();
            }
            else if (totalHoras == metaHoras)
            {
                Console.ForegroundColor= ConsoleColor.DarkYellow;
                Console.WriteLine("Meta atingida!\nNão fez mais do que sua obrigação!");
                return;
                Console.ResetColor();
            }
            else 
            {
                Console.ForegroundColor= ConsoleColor.Red;
                Console.WriteLine("Meta NÃO atingida!\nFuncionário deve passar no RH!");
                Console.WriteLine("Faltaram: " + (metaHoras - totalHoras) + " h.");
                return;
                Console.ResetColor();
            }
            Console.WriteLine("*** FIM DA VERIFICAÇÃO ***");
            Console.ReadLine();

        }
    }
}
