using System;
using System.Collections.Generic;
using System.Text;
using Desafio3.Models;

namespace Desafio3.Repositories;

public class VendedorRepository : IVendedorRepository
{

    private readonly List<Vendedor> _vendedores=new List<Vendedor>();

    public void Adicionar(Vendedor vendedor)
    {
        _vendedores.Add(vendedor);
    }

    public void Remover(int id)
    {
        var vendedor=_vendedores.FirstOrDefault(x => x.Id == id);
        if (vendedor != null)
        {
            _vendedores.Remove(vendedor);
        }
        else throw new Exception("Vendedor não encontrado");
    }

    public Vendedor? BuscarPorId(int id)
    {
        var vendedor = _vendedores.FirstOrDefault(x => x.Id == id);
        return vendedor;
    }


    public List<Vendedor> ListarTodos()
    {
        return _vendedores.ToList();
    }

    public void Atualizar(Vendedor vendedorAtt)
    {
        var vendedorExistente = _vendedores.FirstOrDefault(v=> v.Id == vendedorAtt.Id);

        if(vendedorExistente != null)
        {
            vendedorExistente.Nome = vendedorAtt.Nome;
            vendedorExistente.PercentualComissao=vendedorAtt.PercentualComissao;
        }else throw new Exception("Vendedor não encontrado para atualização.");
    }

  





}
