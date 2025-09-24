using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class filah
    {
                const int tamanho = 15;
                string[] fila = new string[tamanho];
                int total = 0;

                public void Menu()
                {
                    string opcao;
                    do
                    {
                        Console.WriteLine("\n--- Sistema de Fila Hospitalar ---");
                        Console.WriteLine("1 - Cadastrar paciente");
                        Console.WriteLine("2 - Listar pacientes");
                        Console.WriteLine("3 - Atender paciente");
                        Console.WriteLine("4 - Alterar paciente");
                        Console.WriteLine("q - Sair");
                        Console.Write("Escolha: ");
                        opcao = Console.ReadLine().ToLower();

                        switch (opcao)
                        {
                            case "1":
                                Cadastrar();
                                break;
                            case "2":
                                Listar();
                                break;
                            case "3":
                                Atender();
                                break;
                            case "4":
                                Alterar();
                                break;
                            case "q":
                                Console.WriteLine("Saindo...");
                                break;
                            default:
                                Console.WriteLine("Opcao invalida...");
                                break;
                        }

                    } while (opcao != "q");
                }

                void Cadastrar()
                {
                    if (total >= tamanho)
                    {
                        Console.WriteLine("Fila cheia");
                        return;
                    }

                    Console.Write("Nome do paciente: ");
                    string nome = Console.ReadLine();

                    Console.Write(" Preferencial? sim / nao: ");
                    string resposta = Console.ReadLine().ToLower();

                    if (resposta == "sim")
                    {

                        for (int i = total; i > 0; i--)
                        {
                            fila[i] = fila[i - 1];
                        }
                        fila[0] = nome + " (Preferencial)";
                    }
                    else
                    {
                        fila[total] = nome + " (Normal)";
                    }

                    total++;
                    Console.WriteLine("Paciente cadastrado");
                }

                void Listar()
                {
                    if (total == 0) { Console.WriteLine("Fila vazia"); return; }

                    Console.WriteLine("\n--- Lista de Pacientes ---");
                    for (int i = 0; i < total; i++)
                    {
                        Console.WriteLine($"{i + 1}. {fila[i]}");
                    }
                }

                void Atender()
                {
                    if (total == 0) { Console.WriteLine("Nenhum paciente para atender"); return; }

                    Console.WriteLine($"Atendendo: {fila[0]}");

                    for (int i = 0; i < total - 1; i++)
                    {
                        fila[i] = fila[i + 1];
                    }
                    total--;
                }

                void Alterar()
                {
                    if (total == 0) { Console.WriteLine("Fila vazia"); return; }

                    Listar();
                    Console.Write("Numero do paciente a alterar: ");
                    int lista = int.Parse(Console.ReadLine()) - 1;

                    if (lista < 0 || lista >= total) { Console.WriteLine("Paciente invalido"); return; }

                    Console.Write("Novo nome: ");
                    string novoNome = Console.ReadLine();

                    Console.Write("Preferencial? sim / nao: ");
                    string resp = Console.ReadLine().ToLower();

                    fila[lista] = novoNome + (resp == "sim" ? " (Preferencial)" : " (Normal)");

                    Console.WriteLine("Dados atualizados");
                }
            

        }
    }



    

