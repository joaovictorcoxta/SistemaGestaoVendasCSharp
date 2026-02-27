using System;
using System.Collections.Generic;
using System.Text;

namespace Desafio3.Models;

public class Vendedor
{
    public int Id {  get; set; }
    private static int _contadorId = 0;

    public string Nome {  get; set; }
    private decimal _valor;
    public decimal PercentualComissao
    {
        get
        {
            return _valor;
        }
        set
        {
            if (value >= 0 && value <= 50)
            {
                _valor = value;
            }
            else throw new ArgumentOutOfRangeException("O valor deve estar entre 0 e 50.");
        }
    }

    public Vendedor(string nome, decimal percentualComissao)
    {
        _contadorId++;
        Id = _contadorId;
        Nome = nome;
        PercentualComissao = percentualComissao;
    }
}
