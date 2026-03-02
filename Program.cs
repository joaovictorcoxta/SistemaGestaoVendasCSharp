using Desafio3.Models;
using Desafio3.Notifications;
using Desafio3.Repositories;
using Desafio3.Services;
using System.Data;
using System.Net.WebSockets;
using System.Reflection.Metadata;

namespace Desafio3;

public class Program
{
    private static IVendaRepository _vendaRepository=new VendaRepository();
    private static INotificadorRepository _notificador = new EmailNotificador();
    private static IVendedorRepository _vendedorRepository=new VendedorRepository(); 
    private static VendedorService vendedorService=new VendedorService(_vendedorRepository);
    private static VendaService _vendaService=new VendaService(_vendaRepository, _vendedorRepository,_notificador);

 
    public static void Main(string[] args)
    {
        Program program = new Program();

        program.Display();
    }

    void Display()
    {

        bool continuar=true;

        while (continuar)
        {
            Console.WriteLine("Seja bem vindo ao sistema de venda");
            Console.WriteLine("Selecione uma das opções:");
            Console.WriteLine("1-Adicionar Venda");
            Console.WriteLine("2-Adicionar Vendedor");
            Console.WriteLine("3-Ver relatorio");
            Console.WriteLine("Sair-PRESSIONE QUALQUER TECLA...");

            int entrada;

            while(!int.TryParse(Console.ReadLine(), out entrada))
            {
                Console.WriteLine("Valor invalido, tente novamente!");
            }

            switch(entrada)
            {
                case 1:
                    RealizarVenda();
                    break;
                case 2:
                    CriarVendedor();
                    break;
                case 3:
                    ExibirRelatorio();
                    break;
                default:
                    Console.WriteLine("Saindo do sistema, obrigado por utilizar!");
                    continuar = false;
                    break;
            }

        }
        


    } 

    void CriarVendedor()
    {
        Console.WriteLine("----Cadastro de Vendedor----");
        Console.WriteLine("NOME:");
        string nome=Console.ReadLine();

        Console.WriteLine("PERCENTUAL COMISSÃO:");
        decimal comissao;

        while(!decimal.TryParse(Console.ReadLine(), out comissao))
        {
            Console.WriteLine("Valor invalido,tente novamente!");
        }

        var vendedor = new Vendedor(nome,comissao);

        _vendedorRepository.Adicionar(vendedor);

        Console.WriteLine($"Vendedor {vendedor.Nome} Criado com sucesso!");

        Console.Clear();    
        
    }
    
    

    void RealizarVenda()
    {
        Console.WriteLine("REALIZAR VENDA");
        Console.WriteLine("Digite o ID do vendedor");
        int idVendedor;

        while(!int.TryParse(Console.ReadLine(),out idVendedor))
        {
            Console.WriteLine("Digite somente numeros!");
        }

        var vendedor = _vendedorRepository.BuscarPorId(idVendedor);

        if (vendedor != null)
        {
            Console.WriteLine("Digite o valor da venda:");
            decimal valorVenda;
            while (!decimal.TryParse(Console.ReadLine(), out valorVenda))
            {
                Console.WriteLine("Valor invalido! Tente novamente");
            }

            _vendaService.CriarNovaVenda(vendedor.Id, valorVenda);
            Console.Clear() ;
            Console.WriteLine("-----------------------------");
            Console.WriteLine("Venda realizada com sucesso");
            Console.WriteLine($"Vendedor: {vendedor.Nome}");
            Console.WriteLine($"Valor: R${valorVenda}");
            Console.WriteLine("-----------------------------\n\n\n\n");

        }
        else
        {
            Console.Clear();
            Console.WriteLine("Necessario criar vendedor!");
            CriarVendedor();
            Console.Clear();
            Console.WriteLine("Agora é possivel realizar a venda!");
            RealizarVenda();
            

        }
        
    }

    void ExibirRelatorio()
    {
        Console.Clear();
        _vendaService.GerarRankingVendedores();
        Console.ReadKey();
        
    }
}