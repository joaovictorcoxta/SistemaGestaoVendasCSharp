using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;

namespace Desafio3.Models;

public class Venda
{
    public int Id { get; set; }
    private static int _contadorId = 1;

    
    public decimal ValorTotal {  get; set; }
  

    public Vendedor Vendedor { get; set; }

    public DateTime DataVenda { get; set; } 

    public Venda(Vendedor vendedor,decimal valorTotal)
    {
        _contadorId++;
        Id = _contadorId;

        ValorTotal = valorTotal;
        Vendedor = vendedor;
        DataVenda=DateTime.Now;
    }


}
