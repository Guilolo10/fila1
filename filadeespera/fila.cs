using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace filadeespera
{

        internal class fila
        {
            public paciente[] pacientes = new paciente[15];
            public int total = 0;

            public void adicionar(paciente p)
            {
                if (total >= 15)
                {

                    Console.WriteLine("Fila cheia");
                    return;
                }

                if (p.idade >= 60)

                {
                    for (int i = total; i > 0; i--)
                    {
                        pacientes[i] = pacientes[i - 1];
                    }
                    pacientes[0] = p;
                    total++;
                }
                else
                {
                    pacientes[total] = p;

                    total++;

                }
                Console.WriteLine("Paciente adicionado");
            }


            public void listar()
            {
                if (total == 0)
                {
                    Console.WriteLine("Fila vazia");
                    return;
                }
                for (int i = 0; i < total; i++)
                {
                    Console.WriteLine("Nome: " + pacientes[i].nome);
                    Console.WriteLine("Idade: " + pacientes[i].idade);
                    Console.WriteLine("CPF: " + pacientes[i].cpf);
                    Console.WriteLine("Endereço: " + pacientes[i].endereco);
                    Console.WriteLine("Telefone: " + pacientes[i].telefone);
                    Console.WriteLine();
                }
            }


            public void AtenderPaciente()
            {
                if (total == 0)
                {
                    Console.WriteLine("Fila vazia");
                    return;
                }
                Console.WriteLine("Paciente atendido: " + pacientes[0].nome);
                for (int i = 0; i < total - 1; i++)
                {
                    pacientes[i] = pacientes[i + 1];
                }
                total--;
            }

            public void alterarPaciente(int posicao)
            {
                if (posicao < 0 || posicao >= total)
                {
                    Console.WriteLine("Posição não valida");
                    return;
                }
                paciente p = new paciente();

                Console.WriteLine("Digite o nome do paciente:");
                p.nome = Console.ReadLine();

                Console.WriteLine("Digite a idade do paciente:");
                p.idade = int.Parse(Console.ReadLine());

                Console.WriteLine("Digite o CPF do paciente:");
                p.cpf = Console.ReadLine();

                Console.WriteLine("Digite o endereço do paciente:");
                p.endereco = Console.ReadLine();

                Console.WriteLine("Digite o telefone do paciente:");
                p.telefone = Console.ReadLine();

                pacientes[posicao] = p;
                Console.WriteLine("Paciente alterado");
            }
        }
    }


