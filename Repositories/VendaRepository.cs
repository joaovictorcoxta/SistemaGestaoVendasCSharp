using System;
using System.Collections.Generic;
using System.Text;
using Desafio3.Models;

namespace Desafio3.Repositories;

public class VendaRepository : IVendaRepository
{
    private readonly List<Venda> _vendas=new List<Venda>();

    public void Adicionar(Venda venda)
    {
        _vendas.Add(venda);
    }

    public void Remover(int id)
    {
        var venda= _vendas.FirstOrDefault(v=>v.Id==id);
        if (venda != null)
        {
            _vendas.Remove(venda);

        }
        else throw new Exception("Venda não localizada");
    }
    
    public void Atualizar(Venda vendaAtt)
    {
        
        var vendaExistente=_vendas.FirstOrDefault(v=>v.Id==vendaAtt.Id);
        if (vendaExistente != null)
        {
            vendaExistente.Vendedor = vendaAtt.Vendedor;
            vendaExistente.ValorTotal = vendaAtt.ValorTotal;
        }
        else throw new Exception("Venda não localizada");

    }

    public Venda? BuscarPorId(int id)
    {
        var venda= _vendas.FirstOrDefault(venda=>venda.Id==id);
        return venda;
    }

    public List<Venda> ListarVendas()
    {
        return _vendas.ToList();
    }
}
