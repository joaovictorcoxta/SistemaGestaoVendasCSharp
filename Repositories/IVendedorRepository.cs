using Desafio3.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Desafio3.Repositories;

public interface IVendedorRepository
{
    void Adicionar(Vendedor vendedor);


    void Remover(int id);


    Vendedor? BuscarPorId(int id);


    List<Vendedor> ListarTodos();


    void Atualizar(Vendedor vendedorAtt);
 

}
