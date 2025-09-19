using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace feitec
{ 
    class Visitante
    {
        // Propriedades (características) do visitante
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Whatsapp { get; set; }
        public string Cursos { get; set; }
        public string DataVisita { get; set; }

        // Este método retorna uma string formatada com os dados do visitante
        public override string ToString()
        {
            return $"{Nome}, {Email}, {Whatsapp}, {Cursos}, {DataVisita}";
        }
    }

    internal class Program
    {
        static string caminhoArquivo = @"C:\Feitec2025\feitec2025.csv";

        static List<string> cursosDisponiveis = new List<string>
        {
            "Administração",
            "Agronomia",
            "Análise e Desenvolvimento de Sistemas",
            "Arquitetura e Urbanismo",
            "Biomedicina",
            "Bacharelado Interdisciplinar em Saude",
            "Ciências Contábeis",
            "Direito",
            "Enfermagem",
            "Engenharia Cívil",
            "Engenharia Química",
            "Outros"
        };

        static List<Visitante> visitantes = new List<Visitante>();

        static void Main(string[] args)
        {
            CarregarDados();
            int opcao;

            do
            {
                // Limpa a tela para exibir o menu
                Console.Clear();

                Console.WriteLine("╔════════════════════════════════════════════╗");
                Console.WriteLine("║        SISTEMA DE CADASTRO DE VISITANTES   ║");
                Console.WriteLine("╚════════════════════════════════════════════╝");
                Console.WriteLine();

                Console.WriteLine("  [1] - Cadastrar Visitantes");
                Console.WriteLine("  [2] - Listar Visitantes");
                Console.WriteLine("  [0] - Encerrar Sistema");
                Console.WriteLine();

                Console.Write("  Escolha uma opção: ");

                if (!int.TryParse(Console.ReadLine(), out opcao))
                {
                    opcao = -1; // Garante que uma opção inválida será tratada
                }

                switch (opcao)
                {
                    case 0:
                        Console.WriteLine("Encerrando o sistema...");
                        break;
                    case 1:
                        CadastrarVisitante();
                        break;
                    case 2:
                        ListarVisitantes();
                        break;
                    default:
                        Console.WriteLine("Opção Inválida. Tente novamente.");
                        break;
                }

                if (opcao != 0)
                {
                    Console.WriteLine("\nPressione <ENTER> para continuar...");
                    Console.ReadLine();
                }

            } while (opcao != 0); 
        }

        static void CadastrarVisitante()
        {
            Console.Clear();
            Console.WriteLine("--- CADASTRO DE NOVO VISITANTE ---");
            Console.WriteLine();

            Console.Write("Nome Completo: ");
            string nome = Console.ReadLine().ToUpper().Trim();

            // Retorna se o nome estiver em branco para evitar registros vazios
            if (string.IsNullOrWhiteSpace(nome))
            {
                Console.WriteLine("Nome não pode ser vazio. Cadastro cancelado.");
                return;
            }

            Console.Write("E-mail: ");
            string email = Console.ReadLine().ToLower().Trim();


            Console.Write("Whatsapp: ");
            string whatsapp = LerTelefone(); 


            Console.WriteLine("\n--- Cursos de Interesse ---");
            Console.WriteLine("  Informe os números separados por vírgula (ex: 1,3,4)");

            // Lista os cursos disponíveis de forma numerada
            for (int i = 0; i < cursosDisponiveis.Count; i++)
            {
                Console.WriteLine($"  [{i + 1}] - {cursosDisponiveis[i]}");
            }

            Console.Write("\n  Sua escolha: ");
            string entradaCursos = Console.ReadLine();


            List<string> cursoSelecionado = new List<string>();
            foreach (var item in entradaCursos.Split(','))
            {
                if (int.TryParse(item.Trim(), out int indice) && indice >= 1 && indice <= cursosDisponiveis.Count)
                {
                    cursoSelecionado.Add(cursosDisponiveis[indice - 1]);
                }
            }

            string cursos = string.Join(",", cursoSelecionado);
            string data = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            visitantes.Add(new Visitante
            {
                Nome = nome,
                Email = email,
                Whatsapp = whatsapp,
                Cursos = cursos,
                DataVisita = data
            });

            SalvarDados();
        }

        static void ListarVisitantes()
        {
            Console.Clear();
            Console.WriteLine("--- LISTA DE VISITANTES CADASTRADOS ---");
            Console.WriteLine();

            if (visitantes.Count == 0)
            {
                Console.WriteLine("Nenhum visitante cadastrado.");
                return;
            }

            int i = 1;
            foreach (var v in visitantes)
            {
                Console.WriteLine($"  {i++} - Nome: {v.Nome}");
                Console.WriteLine($"      E-mail: {v.Email}");
                Console.WriteLine($"      Whatsapp: {v.Whatsapp}");
                Console.WriteLine($"      Cursos: {v.Cursos}");
                Console.WriteLine($"      Data da Visita: {v.DataVisita}");
                Console.WriteLine("  -----------------------------------");
            }
        }

        static void SalvarDados()
        {
            try
            {
                string pasta = Path.GetDirectoryName(caminhoArquivo);
                if (!string.IsNullOrEmpty(pasta) && !Directory.Exists(pasta))
                {
                    Directory.CreateDirectory(pasta);
                }

                // Escreve os dados no arquivo
                using (StreamWriter sw = new StreamWriter(caminhoArquivo))
                {
                    foreach (var v in visitantes)
                    {
                        sw.WriteLine($"{v.Nome};{v.Email};{v.Whatsapp};{v.Cursos};{v.DataVisita}");
                    }
                }
                Console.WriteLine("\nSucesso! Visitante cadastrado e salvo.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nErro ao salvar os dados: {ex.Message}");
            }
        }

        static void CarregarDados()
        {
            if (!File.Exists(caminhoArquivo))
            {
                return; 
            }

            visitantes.Clear(); 

            try
            {
                using (StreamReader sr = new StreamReader(caminhoArquivo))
                {
                    string linha;
                    while ((linha = sr.ReadLine()) != null)
                    {
                        var partes = linha.Split(';');
                        if (partes.Length == 5)
                        {
                            visitantes.Add(new Visitante
                            {
                                Nome = partes[0],
                                Email = partes[1],
                                Whatsapp = partes[2],
                                Cursos = partes[3],
                                DataVisita = partes[4],
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nErro ao carregar os dados: {ex.Message}");
            }
        }

        static string LerTelefone()
        {
            string telefone;
            Regex regexTelefone = new Regex(@"^\(?\d{2}\)?\d{4,5}-?\d{4}$");

            do
            {
                Console.WriteLine("  Formato: (99)99999-9999");
                telefone = Console.ReadLine().Trim();

                if (!regexTelefone.IsMatch(telefone))
                {
                    Console.WriteLine("  Telefone inválido. Tente novamente.");
                }
            } while (!regexTelefone.IsMatch(telefone));

            return telefone;
        }
    }
}