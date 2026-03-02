using Desafio3.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using Desafio3.Models;

namespace Desafio3.Services;

public class VendaService
{
    private readonly IVendaRepository _vendaRepository;
    private readonly IVendedorRepository _vendedorRepository;
    private readonly INotificadorRepository _notificador;

    public VendaService(IVendaRepository vendaRepository, IVendedorRepository vendedorRepository,INotificadorRepository notificadorRepository)
    {   
        _vendaRepository = vendaRepository;
        _vendedorRepository = vendedorRepository;
        _notificador=notificadorRepository;
    }

    
    public void CriarNovaVenda(int vendedorId,decimal valorTotal)
    {
        var vendedor=_vendedorRepository.BuscarPorId(vendedorId);
        
        if (vendedor == null)
        {
            throw new Exception("Vendedor não encontrado.");


        }
       
        var novaVenda = new Venda(vendedor, valorTotal)
        {
            DataVenda = DateTime.Now
        };

        _vendaRepository.Adicionar(novaVenda);
        _notificador.Enviar($"Parabens {vendedor.Nome}, voce realizou uma nova venda!");
    }

    public void GerarRankingVendedores()
    {   
        var _vendas=_vendaRepository.ListarVendas();
        var ranking = _vendas
            .GroupBy(v => v.Vendedor) // 1. Agrupa pelo OBJETO Vendedor completo
            .Select(grupo => new
            {
                NomeVendedor = grupo.Key.Nome, // A "Key" aqui é o objeto Vendedor
                TotalVendido = grupo.Sum(v => v.ValorTotal), // Soma as vendas do grupo
                                                             // Calcula a comissão: (Soma * Percentual) / 100
                ComissaoTotal = grupo.Sum(v => v.ValorTotal) * (grupo.Key.PercentualComissao / 100m)
            })
            .OrderByDescending(r => r.ComissaoTotal) // 2. Ordena pelo maior ganho
            .ToList();

        // 3. Exibição
        Console.WriteLine("--- RANKING DE COMISSÕES ---");
        foreach (var item in ranking)
        {
            Console.WriteLine($"{item.NomeVendedor}: Total Vendas {item.TotalVendido:C} | Comissão: {item.ComissaoTotal:C}");
        }
    }

}
