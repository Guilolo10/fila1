using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace filadeespera
{
    internal class Program
    {
        static void Main(string[] args)
        {
            fila fila = new fila();
            string opcao = "";
            while (opcao != "q")
            {
                Console.WriteLine("1 - Cadastrar paciente");
                Console.WriteLine("2 - Listar pacientes");
                Console.WriteLine("3 - Atender");
                Console.WriteLine("4- Alterar");
                Console.WriteLine("q - Sair");
                Console.Write("Opção: ");
                opcao = Console.ReadLine();

                if (opcao == "1")
                {
                    paciente p = new paciente();
                    Console.Write("Nome: ");
                    p.nome = Console.ReadLine();

                    Console.Write("Idade: ");
                    p.idade = int.Parse(Console.ReadLine());

                    Console.Write("CPF: ");
                    p.cpf = Console.ReadLine();

                    Console.Write("Endereço: ");
                    p.endereco = Console.ReadLine();

                    Console.Write("Telefone: ");
                    p.telefone = Console.ReadLine();

                    fila.adicionar(p);
                }
                else if (opcao == "2")
                {
                    fila.listar();
                }
                else if (opcao == "3")
                {
                    fila.AtenderPaciente();
                }
                else if (opcao == "4")
                {
                    fila.listar();
                    Console.Write("Digite o numero do paciente a alterar:");
                    int posicao = int.Parse(Console.ReadLine());
                    fila.alterarPaciente(posicao - 1);

                }
                else if (opcao == "q")
                {
                    Console.WriteLine("Saindo do Sistema");
                }
                else
                {
                    Console.WriteLine("Opção indisponivel");
                }



            }

        }
    }
}
        
    

