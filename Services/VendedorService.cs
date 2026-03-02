using Desafio3.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using Desafio3.Models;

namespace Desafio3.Services;

public class VendedorService
{
    private readonly IVendedorRepository _repository;

    public VendedorService(IVendedorRepository repository)
    {
        _repository = repository;
    }

    public void CriarVendedor(Vendedor vendedor)
    {
        try
        {
            _repository.Adicionar(vendedor);
        }catch(ArgumentOutOfRangeException ex)
        {
            throw new ArgumentException($"Erro de Validação: {ex.Message}");
        }
        catch(Exception ex)
        {
            throw new Exception($"Ocorreu um erro inesperado: {ex.Message}",ex);
        }
    }

    public void RemoverVendedor(int id)
    {
        try
        {
            var vendedor = _repository.BuscarPorId(id);
            if (vendedor == null)
            {
                throw new KeyNotFoundException($"Vendedor com ID {id} não encontrado.");
            }

            _repository.Remover(id);
        }
        catch (KeyNotFoundException ex)
        {
            throw new Exception($"Erro ao remover: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            throw new Exception($"Erro inesperado ao remover o vendedor: {ex.Message}", ex);
        }
    }

    public void AtualizarVendedor(int id)
    {
        try
        {
            var vendedor = _repository.BuscarPorId(id);
            if(vendedor == null)
            {
                throw new KeyNotFoundException($"Vendedor com ID {id} não encontrado.");
            }

            _repository.Atualizar(vendedor);
        }
        catch (KeyNotFoundException ex)
        {
            throw new Exception($"Erro ao atualizar: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            throw new Exception($"Erro inesperado ao atualizar o vendedor: {ex.Message}", ex);
        }

    }




}
