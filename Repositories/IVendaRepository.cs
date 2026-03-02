using System;
using System.Collections.Generic;
using System.Text;
using Desafio3.Models;

namespace Desafio3.Repositories;

public interface IVendaRepository
{
    void Adicionar(Venda venda);

    void Remover(int id);

    void Atualizar(Venda vendaAtt);

    Venda? BuscarPorId(int id);

    List<Venda> ListarVendas();




}
